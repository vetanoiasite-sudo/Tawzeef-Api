using Microsoft.Extensions.Configuration;
using Tawzeef.Application.Common;
using Tawzeef.Application.Features.Notifications;
using Tawzeef.Domain.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.JobSeekers;
using Tawzeef.Domain.Entities.Offices;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.JobAdvertisements;

public class JobAdvertisementReviewService(
    IUnitOfWork uow, INotificationService notificationService,
    IFileStorage fileStorage, IConfiguration configuration) : IJobAdvertisementReviewService
{
    // Same shared "what can an office attach" policy as every other upload in this app
    // (RBAC_PERMISSIONS.md §0 item 24) — a receipt is just as likely to be a photo as a PDF scan.
    private static readonly string[] ReceiptAllowedMimeTypes =
    [
        "application/pdf",
        "image/jpeg",
        "image/png",
    ];
    private const long DefaultMaxFileSizeBytes = 2 * 1024 * 1024;

    public async Task<ServiceResult<PagedResult<JobAdvertisementListItemDto>>> ListQueueAsync(
        Guid officeId, JobAdvertisementQueryDto query, CancellationToken ct = default)
    {
        var pageIndex = Math.Max(query.PageIndex, 0);
        var pageSize = query.PageSize is > 0 and <= 100 ? query.PageSize : 20;

        // Confirmed 2026-11-30: "awaiting payment" is no longer a status (approval publishes
        // directly) — it's Published ads with no Paid AdvertisementPayment yet. Compute the paid
        // ad-id set once, up front, so it can be plugged into the same paged predicate below.
        var paidAdIds = query.AwaitingPaymentOnly == true
            ? (await uow.Repository<AdvertisementPayment>().ListAsync(
                p => p.OfficeId == officeId && p.PaymentStatus == PaymentStatus.Paid, ct: ct))
                .Select(p => p.JobAdvertisementId).ToHashSet()
            : null;

        var page = await uow.Repository<JobAdvertisement>().PageAsync(
            pageIndex,
            pageSize,
            a => a.OfficeId == officeId
                && (!query.Status.HasValue || a.Status == query.Status.Value)
                && (paidAdIds == null || !paidAdIds.Contains(a.Id)),
            orderBy: a => a.CreationDate,
            descending: true,
            ct: ct);

        var employerIds = page.Items.Select(a => a.EmployerId).Distinct().ToList();
        var employers = employerIds.Count == 0
            ? []
            : await uow.Repository<Employer>().ListAsync(e => employerIds.Contains(e.Id), ct: ct);
        var namesByEmployer = employers.ToDictionary(e => e.Id, e => e.DisplayName);

        var categoryNamesById = await GetCategoryNamesByIdAsync(
            page.Items.SelectMany(a => new[] { a.CategoryId, a.SuggestedCategoryId }), ct);

        var packageIds = page.Items.Where(a => a.JobAdvertisementPackageId.HasValue).Select(a => a.JobAdvertisementPackageId!.Value).Distinct().ToList();
        var packagesById = packageIds.Count == 0
            ? new Dictionary<Guid, JobAdvertisementPackage>()
            : (await uow.Repository<JobAdvertisementPackage>().ListAsync(p => packageIds.Contains(p.Id), ct: ct)).ToDictionary(p => p.Id);

        return ServiceResult<PagedResult<JobAdvertisementListItemDto>>.Success(new PagedResult<JobAdvertisementListItemDto>
        {
            Items = page.Items.Select(a => a.ToListItemDto(
                namesByEmployer.GetValueOrDefault(a.EmployerId),
                a.CategoryId.HasValue ? categoryNamesById.GetValueOrDefault(a.CategoryId.Value) : null,
                suggestedCategoryName: a.SuggestedCategoryId.HasValue ? categoryNamesById.GetValueOrDefault(a.SuggestedCategoryId.Value) : null,
                package: a.JobAdvertisementPackageId.HasValue ? packagesById.GetValueOrDefault(a.JobAdvertisementPackageId.Value) : null)).ToList(),
            PageIndex = page.PageIndex,
            PageSize = page.PageSize,
            TotalCount = page.TotalCount,
        });
    }

    private async Task<Dictionary<Guid, string>> GetCategoryNamesByIdAsync(IEnumerable<Guid?> categoryIds, CancellationToken ct)
    {
        var ids = categoryIds.Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();
        if (ids.Count == 0) return [];
        var categories = await uow.Repository<JobCategory>().ListAsync(c => ids.Contains(c.Id), ct: ct);
        return categories.ToDictionary(c => c.Id, c => c.Name);
    }

    public async Task<ServiceResult<JobAdvertisementDto>> GetByIdAsync(Guid officeId, Guid id, CancellationToken ct = default)
    {
        var ad = await uow.Repository<JobAdvertisement>().FindAsync(a => a.Id == id && a.OfficeId == officeId, ct: ct);
        if (ad is null) return ServiceResult<JobAdvertisementDto>.NotFound("الإعلان ده مش موجود.");

        // Same implicit-transition convention as every other review queue in this codebase.
        if (ad.Status == JobAdvertisementStatus.SubmittedForReview)
        {
            ad.Status = JobAdvertisementStatus.UnderReview;
            uow.Repository<JobAdvertisement>().Update(ad);
            await uow.SaveChangesAsync(ct);
        }

        var employer = await uow.Repository<Employer>().FindAsync(e => e.Id == ad.EmployerId, ct: ct);
        var payment = await uow.Repository<AdvertisementPayment>().FindAsync(p => p.JobAdvertisementId == ad.Id, ct: ct);
        var categoryName = await GetCategoryNameAsync(ad.CategoryId, ct);
        var suggestedCategoryName = await GetCategoryNameAsync(ad.SuggestedCategoryId, ct);
        var package = await LoadPackageAsync(ad.JobAdvertisementPackageId, ct);
        return ServiceResult<JobAdvertisementDto>.Success(
            ad.ToDto(payment, employer?.DisplayName, categoryName, suggestedCategoryName: suggestedCategoryName, package: package));
    }

    public async Task<ServiceResult<JobAdvertisementDto>> UpdateAsync(
        Guid officeId, Guid id, UpdateJobAdvertisementDto dto, CancellationToken ct = default)
    {
        var ad = await uow.Repository<JobAdvertisement>().FindAsync(a => a.Id == id && a.OfficeId == officeId, ct: ct);
        if (ad is null) return ServiceResult<JobAdvertisementDto>.NotFound("الإعلان ده مش موجود.");

        // Reuses the exact same field-application logic as the employer's own create/update path
        // (JobAdvertisementMapping.ApplyFrom) — deliberately no Published -> UnderReview demotion
        // here (this method's own doc comment on the interface explains why). ApplyFrom only ever
        // touches the employer's free-text Category suggestion, never CategoryId — the office's
        // own category assignment is untouched by this action, use AssignCategoryAsync for that.
        // The office's own edit form never sends a package choice (that's the employer's call,
        // made once at creation — confirmed 2026-11-30), so preserve whatever package the ad
        // already carries instead of letting ApplyFrom zero it out from dto's empty Guid.
        var existingPackageId = ad.JobAdvertisementPackageId;
        ad.ApplyFrom(dto);
        ad.JobAdvertisementPackageId = existingPackageId;
        uow.Repository<JobAdvertisement>().Update(ad);
        await uow.SaveChangesAsync(ct);

        var employer = await uow.Repository<Employer>().FindAsync(e => e.Id == ad.EmployerId, ct: ct);
        var payment = await uow.Repository<AdvertisementPayment>().FindAsync(p => p.JobAdvertisementId == ad.Id, ct: ct);
        var categoryName = await GetCategoryNameAsync(ad.CategoryId, ct);
        var suggestedCategoryName = await GetCategoryNameAsync(ad.SuggestedCategoryId, ct);
        var package = await LoadPackageAsync(ad.JobAdvertisementPackageId, ct);
        return ServiceResult<JobAdvertisementDto>.Success(
            ad.ToDto(payment, employer?.DisplayName, categoryName, suggestedCategoryName: suggestedCategoryName, package: package));
    }

    public async Task<ServiceResult<List<JobCategoryDto>>> ListCategoriesAsync(CancellationToken ct = default)
    {
        var categories = await uow.Repository<JobCategory>().ListAsync(c => c.IsActive, ct: ct);
        return ServiceResult<List<JobCategoryDto>>.Success(categories
            .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
            .Select(c => new JobCategoryDto { Id = c.Id, Name = c.Name, DisplayOrder = c.DisplayOrder })
            .ToList());
    }

    public async Task<ServiceResult<JobAdvertisementDto>> AssignCategoryAsync(
        Guid officeId, Guid id, AssignJobCategoryDto dto, CancellationToken ct = default)
    {
        var ad = await uow.Repository<JobAdvertisement>().FindAsync(a => a.Id == id && a.OfficeId == officeId, ct: ct);
        if (ad is null) return ServiceResult<JobAdvertisementDto>.NotFound("الإعلان ده مش موجود.");

        Guid categoryId;
        if (dto.ExistingCategoryId.HasValue)
        {
            var existing = await uow.Repository<JobCategory>().FindAsync(c => c.Id == dto.ExistingCategoryId.Value && c.IsActive, ct: ct);
            if (existing is null) return ServiceResult<JobAdvertisementDto>.Invalid("التخصص ده مش موجود.");
            categoryId = existing.Id;
        }
        else if (!string.IsNullOrWhiteSpace(dto.NewCategoryName))
        {
            var name = dto.NewCategoryName.Trim();
            var duplicate = await uow.Repository<JobCategory>().FindAsync(c => c.Name == name, ct: ct);
            if (duplicate is not null)
            {
                categoryId = duplicate.Id; // Already exists (maybe created by another reviewer just now) — reuse it, don't duplicate.
            }
            else
            {
                var existingCategories = await uow.Repository<JobCategory>().ListAsync(ct: ct);
                var nextDisplayOrder = existingCategories.Count == 0 ? 0 : existingCategories.Max(c => c.DisplayOrder) + 1;
                var newCategory = new JobCategory { Id = Guid.NewGuid(), Name = name, DisplayOrder = nextDisplayOrder };
                await uow.Repository<JobCategory>().AddAsync(newCategory, ct);
                categoryId = newCategory.Id;
            }
        }
        else
        {
            return ServiceResult<JobAdvertisementDto>.Invalid("اختار تخصص موجود أو اكتب اسم تخصص جديد.");
        }

        ad.CategoryId = categoryId;
        uow.Repository<JobAdvertisement>().Update(ad);
        await uow.SaveChangesAsync(ct);

        var employer = await uow.Repository<Employer>().FindAsync(e => e.Id == ad.EmployerId, ct: ct);
        var categoryName = await GetCategoryNameAsync(ad.CategoryId, ct);
        var package = await LoadPackageAsync(ad.JobAdvertisementPackageId, ct);
        return ServiceResult<JobAdvertisementDto>.Success(
            ad.ToDto(employerDisplayName: employer?.DisplayName, categoryName: categoryName, package: package));
    }

    private async Task<string?> GetCategoryNameAsync(Guid? categoryId, CancellationToken ct)
    {
        if (!categoryId.HasValue) return null;
        var category = await uow.Repository<JobCategory>().FindAsync(c => c.Id == categoryId.Value, ct: ct);
        return category?.Name;
    }

    public async Task<ServiceResult<JobAdvertisementDto>> ApproveAsync(Guid officeId, Guid reviewerId, Guid id, CancellationToken ct = default)
    {
        var ad = await uow.Repository<JobAdvertisement>().FindAsync(a => a.Id == id && a.OfficeId == officeId, ct: ct);
        if (ad is null) return ServiceResult<JobAdvertisementDto>.NotFound("الإعلان ده مش موجود.");
        if (ad.Status != JobAdvertisementStatus.UnderReview)
            return ServiceResult<JobAdvertisementDto>.Conflict("الإعلان ده مش تحت المراجعة دلوقتي.");
        // Confirmed 2026-11-23: the office must assign a real category before approving —
        // JobAdvertisement.CategoryId's doc comment.
        if (ad.CategoryId is null)
            return ServiceResult<JobAdvertisementDto>.Invalid("حدد تخصص للإعلان قبل ما توافق عليه.");

        // Confirmed 2026-11-30 (real behavior change, reported by the user): approval publishes the
        // ad immediately — job seekers can see and apply right away — instead of waiting for
        // payment. Payment only unlocks the employer's view of applicant contact info/CV
        // (ApplicantReviewService's own payment gate, untouched and still fully correct on its own,
        // independent of ad.Status). The employer already picked a package at creation time
        // (JobAdvertisement.JobAdvertisementPackageId), so duration/CV-limit are known now, not at
        // a later payment-confirm step — JobAdvertisementStatus.ApprovedAwaitingPayment is no
        // longer reached by this transition (kept in the enum for old data, never produced again).
        var package = await LoadPackageAsync(ad.JobAdvertisementPackageId, ct);
        if (package is null) return ServiceResult<JobAdvertisementDto>.Invalid("الإعلان ده مفيهوش باقة محددة.");

        ad.Status = JobAdvertisementStatus.Published;
        ad.ApprovedBy = reviewerId;
        ad.ApprovedAt = DateTime.UtcNow;
        ad.RejectionReason = null;
        ad.PublishedAt = DateTime.UtcNow;
        ad.ExpiresAt = ad.PublishedAt.Value.AddDays(package.DurationDays);
        uow.Repository<JobAdvertisement>().Update(ad);

        // Confirmed 2026-12-01: the approval message tells the employer who to pay, when the
        // office has set one — EmploymentOffice.PaymentContactPhone's doc comment. Silently
        // omitted (no broken placeholder) for an office that hasn't set one yet.
        var office = await uow.Repository<EmploymentOffice>().FindAsync(o => o.Id == officeId, ct: ct);
        var paymentContactSuffix = string.IsNullOrWhiteSpace(office?.PaymentContactPhone)
            ? string.Empty
            : $" برجاء سداد مستحقات الإعلان من خلال التواصل مع {office.PaymentContactPhone}.";

        await NotifyEmployerAsync(
            ad, "JobAdvertisement.Approved",
            $"تم نشر إعلانك \"{ad.Title}\" — الباحثين عن عمل يقدروا يقدّموا عليه دلوقتي. أكّد السداد عشان تقدر تشوف بيانات المتقدمين.{paymentContactSuffix}", ct);
        await NotifyMatchingJobSeekersAsync(ad, ct);

        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobAdvertisementDto>.Success(ad.ToDto(package: package));
    }

    public async Task<ServiceResult<JobAdvertisementDto>> RejectAsync(Guid officeId, Guid reviewerId, Guid id, string reason, CancellationToken ct = default)
    {
        var ad = await uow.Repository<JobAdvertisement>().FindAsync(a => a.Id == id && a.OfficeId == officeId, ct: ct);
        if (ad is null) return ServiceResult<JobAdvertisementDto>.NotFound("الإعلان ده مش موجود.");
        if (ad.Status != JobAdvertisementStatus.UnderReview)
            return ServiceResult<JobAdvertisementDto>.Conflict("الإعلان ده مش تحت المراجعة دلوقتي.");

        ad.Status = JobAdvertisementStatus.Rejected;
        ad.RejectionReason = reason.Trim();
        uow.Repository<JobAdvertisement>().Update(ad);

        // WORKFLOWS_AND_STATE_MACHINES.md §5 transition table: "Notification -> Employer".
        await NotifyEmployerAsync(ad, "JobAdvertisement.Rejected", $"تم رفض إعلان \"{ad.Title}\" — السبب: {ad.RejectionReason}", ct);

        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobAdvertisementDto>.Success(ad.ToDto());
    }

    private async Task NotifyEmployerAsync(JobAdvertisement ad, string eventType, string message, CancellationToken ct)
    {
        var employer = await uow.Repository<Employer>().FindAsync(e => e.Id == ad.EmployerId, ct: ct);
        if (employer is null) return;
        await notificationService.CreateAsync(ad.OfficeId, employer.UserId, eventType, message, nameof(JobAdvertisement), ad.Id, ct);
    }

    /// <summary>peppy-greeting-lighthouse.md's plan, item 4: every job seeker this office approved
    /// whose own DesiredCategoryId matches this now-published ad's category gets an FYI — one way,
    /// no reply expected. Only this office's own approved seekers, same tenant-isolation convention
    /// as everywhere else (JobApplicationService.CreateAsync's own office-approval gate).</summary>
    private async Task NotifyMatchingJobSeekersAsync(JobAdvertisement ad, CancellationToken ct)
    {
        if (ad.CategoryId is null) return;

        var candidates = await uow.Repository<JobSeekerOfficeApplication>().ListAsync(
            a => a.OfficeId == ad.OfficeId && a.ReviewStatus == JobSeekerReviewStatus.Approved && a.EmployedAt == null, ct: ct);
        if (candidates.Count == 0) return;

        var jobSeekerIds = candidates.Select(a => a.JobSeekerId).Distinct().ToList();
        var profiles = await uow.Repository<JobSeekerProfile>().ListAsync(
            p => jobSeekerIds.Contains(p.Id) && p.DesiredCategoryId == ad.CategoryId, ct: ct);

        var office = await uow.Repository<EmploymentOffice>().FindAsync(o => o.Id == ad.OfficeId, ct: ct);
        var officeName = office?.ArName ?? office?.Name ?? string.Empty;

        foreach (var profile in profiles)
        {
            await notificationService.CreateAsync(
                ad.OfficeId, profile.UserId, "JobAdvertisement.NewInCategory",
                $"في وظيفة جديدة في تخصصك: \"{ad.Title}\" في {officeName}.",
                nameof(JobAdvertisement), ad.Id, ct);
        }
    }

    public async Task<ServiceResult<JobAdvertisementDto>> PauseAsync(Guid officeId, Guid id, CancellationToken ct = default)
    {
        var ad = await uow.Repository<JobAdvertisement>().FindAsync(a => a.Id == id && a.OfficeId == officeId, ct: ct);
        if (ad is null) return ServiceResult<JobAdvertisementDto>.NotFound("الإعلان ده مش موجود.");
        if (ad.Status != JobAdvertisementStatus.Published)
            return ServiceResult<JobAdvertisementDto>.Conflict("الإيقاف بيكون بس للإعلان المنشور.");

        ad.Status = JobAdvertisementStatus.Paused;
        uow.Repository<JobAdvertisement>().Update(ad);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobAdvertisementDto>.Success(ad.ToDto(package: await LoadPackageAsync(ad.JobAdvertisementPackageId, ct)));
    }

    public async Task<ServiceResult<JobAdvertisementDto>> ResumeAsync(Guid officeId, Guid id, CancellationToken ct = default)
    {
        var ad = await uow.Repository<JobAdvertisement>().FindAsync(a => a.Id == id && a.OfficeId == officeId, ct: ct);
        if (ad is null) return ServiceResult<JobAdvertisementDto>.NotFound("الإعلان ده مش موجود.");
        if (ad.Status != JobAdvertisementStatus.Paused)
            return ServiceResult<JobAdvertisementDto>.Conflict("الاستئناف بيكون بس للإعلان الموقوف.");

        ad.Status = JobAdvertisementStatus.Published;
        uow.Repository<JobAdvertisement>().Update(ad);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobAdvertisementDto>.Success(ad.ToDto(package: await LoadPackageAsync(ad.JobAdvertisementPackageId, ct)));
    }

    public async Task<ServiceResult<JobAdvertisementDto>> ConfirmPaymentAsync(
        Guid officeId, Guid reviewerId, Guid id,
        Stream receiptContent, string receiptFileName, string receiptContentType, long receiptFileSizeBytes,
        CancellationToken ct = default)
    {
        var ad = await uow.Repository<JobAdvertisement>().FindAsync(a => a.Id == id && a.OfficeId == officeId, ct: ct);
        if (ad is null) return ServiceResult<JobAdvertisementDto>.NotFound("الإعلان ده مش موجود.");
        if (ad.Status != JobAdvertisementStatus.Published)
            return ServiceResult<JobAdvertisementDto>.Conflict("تأكيد السداد بيكون بس للإعلان المنشور.");

        // Still a SELECT-then-INSERT race under concurrent requests on its own (confirmed
        // 2026-12-02) — AdvertisementPaymentConfiguration's unique index on JobAdvertisementId is
        // the DB-level backstop that actually prevents two Paid rows for the same ad.
        var existingPayment = await uow.Repository<AdvertisementPayment>().FindAsync(p => p.JobAdvertisementId == ad.Id, ct: ct);
        if (existingPayment is not null) return ServiceResult<JobAdvertisementDto>.Conflict("الإعلان ده اتدفع بالفعل.");

        // Confirmed 2026-11-30: no package choice here anymore — the employer already picked one at
        // creation (JobAdvertisement.JobAdvertisementPackageId), this just confirms payment against
        // it. IsActive isn't re-checked: the employer committed to it while it was active, the
        // office deactivating it later shouldn't block them getting what they already agreed to pay
        // for (same reasoning as the commercial-ads feature's own ConfirmPaymentAsync).
        var package = await LoadPackageAsync(ad.JobAdvertisementPackageId, ct);
        if (package is null) return ServiceResult<JobAdvertisementDto>.NotFound("الباقة غير موجودة.");

        if (!ReceiptAllowedMimeTypes.Contains(receiptContentType, StringComparer.OrdinalIgnoreCase))
            return ServiceResult<JobAdvertisementDto>.Invalid("نوع الملف غير مدعوم — يُسمح فقط بـ PDF وJPG وPNG.");

        var maxSizeBytes = configuration.GetValue<long?>("Uploads:MaxFileSizeBytes") ?? DefaultMaxFileSizeBytes;
        if (receiptFileSizeBytes <= 0 || receiptFileSizeBytes > maxSizeBytes)
            return ServiceResult<JobAdvertisementDto>.Invalid($"حجم الملف كبير جدًا — الحد الأقصى {maxSizeBytes / (1024 * 1024)} ميجابايت.");

        var receiptStorageKey = await fileStorage.SaveAsync(receiptContent, receiptFileName, receiptContentType, ct);

        // Deliberate v1 simplification (no payment gateway exists, no "initiate payment" route is
        // documented either): one manual office action records the payment AND publishes the ad,
        // collapsing the diagram's PaymentPending step rather than exposing an endpoint for a
        // transition nothing can ever trigger. WORKFLOWS_AND_STATE_MACHINES.md §5/§6.
        var payment = new AdvertisementPayment
        {
            Id = Guid.NewGuid(),
            OfficeId = officeId,
            EmployerId = ad.EmployerId,
            JobAdvertisementId = ad.Id,
            Amount = package.Price,
            Currency = package.Currency,
            PaymentStatus = PaymentStatus.Paid,
            PaymentMethod = "Manual",
            PaidAt = DateTime.UtcNow,
            RecordedBy = reviewerId,
            ReceiptStorageKey = receiptStorageKey,
            ReceiptOriginalFileName = receiptFileName,
            ReceiptContentType = receiptContentType,
        };
        await uow.Repository<AdvertisementPayment>().AddAsync(payment, ct);

        // Confirmed 2026-11-30: Status/PublishedAt/ExpiresAt/CvViewLimit are NOT touched here
        // anymore — they were already set at ApproveAsync (the ad has been live since approval).
        // This action only records the payment, which is what unlocks the employer's view of
        // applicant contact info/CV (ApplicantReviewService's own payment gate).
        await NotifyEmployerAsync(ad, "JobAdvertisement.Published", $"تم تأكيد سداد إعلانك \"{ad.Title}\" — بيانات المتقدمين بقت متاحة لك دلوقتي.", ct);

        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobAdvertisementDto>.Success(ad.ToDto(payment, package: package));
    }

    private Task<JobAdvertisementPackage?> LoadPackageAsync(Guid? packageId, CancellationToken ct) =>
        packageId.HasValue
            ? uow.Repository<JobAdvertisementPackage>().FindAsync(p => p.Id == packageId.Value, ct: ct)
            : Task.FromResult<JobAdvertisementPackage?>(null);
}
