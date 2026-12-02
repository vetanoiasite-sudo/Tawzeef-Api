using Tawzeef.Application.Common;
using Tawzeef.Application.Features.JobAdvertisementPackages;
using Tawzeef.Application.Features.Notifications;
using Tawzeef.Domain.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.Offices;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.JobAdvertisements;

public class JobAdvertisementService(IUnitOfWork uow, INotificationService notificationService) : IJobAdvertisementService
{
    public async Task<ServiceResult<IReadOnlyList<JobAdvertisementPackageDto>>> ListActivePackagesForOfficeAsync(Guid officeId, CancellationToken ct = default)
    {
        var packages = await uow.Repository<JobAdvertisementPackage>().ListAsync(p => p.OfficeId == officeId && p.IsActive, ct: ct);
        return ServiceResult<IReadOnlyList<JobAdvertisementPackageDto>>.Success(
            packages.OrderBy(p => p.Level).Select(p => p.ToDto()).ToList());
    }

    public async Task<ServiceResult<PagedResult<JobAdvertisementListItemDto>>> ListMineAsync(
        Guid userId, JobAdvertisementQueryDto query, CancellationToken ct = default)
    {
        var employer = await uow.Repository<Employer>().FindAsync(e => e.UserId == userId, ct: ct);
        if (employer is null) return ServiceResult<PagedResult<JobAdvertisementListItemDto>>.NotFound("مفيش حساب صاحب عمل مربوط بالمستخدم ده.");

        var pageIndex = Math.Max(query.PageIndex, 0);
        var pageSize = query.PageSize is > 0 and <= 100 ? query.PageSize : 20;

        var page = await uow.Repository<JobAdvertisement>().PageAsync(
            pageIndex,
            pageSize,
            a => a.EmployerId == employer.Id && (!query.Status.HasValue || a.Status == query.Status.Value),
            orderBy: a => a.CreationDate,
            descending: true,
            ct: ct);

        // Shown now that an employer may post through several offices (confirmed 2026-11-24) —
        // their own list no longer implies just one.
        var officeIds = page.Items.Select(a => a.OfficeId).Distinct().ToList();
        var officeNamesById = officeIds.Count == 0
            ? new Dictionary<Guid, string>()
            : (await uow.Repository<EmploymentOffice>().ListAsync(o => officeIds.Contains(o.Id), ct: ct))
                .ToDictionary(o => o.Id, o => o.ArName ?? o.Name);

        var suggestedCategoryIds = page.Items.Where(a => a.SuggestedCategoryId.HasValue).Select(a => a.SuggestedCategoryId!.Value).Distinct().ToList();
        var suggestedCategoryNamesById = suggestedCategoryIds.Count == 0
            ? new Dictionary<Guid, string>()
            : (await uow.Repository<JobCategory>().ListAsync(c => suggestedCategoryIds.Contains(c.Id), ct: ct))
                .ToDictionary(c => c.Id, c => c.Name);

        var packageIds = page.Items.Where(a => a.JobAdvertisementPackageId.HasValue).Select(a => a.JobAdvertisementPackageId!.Value).Distinct().ToList();
        var packagesById = packageIds.Count == 0
            ? new Dictionary<Guid, JobAdvertisementPackage>()
            : (await uow.Repository<JobAdvertisementPackage>().ListAsync(p => packageIds.Contains(p.Id), ct: ct)).ToDictionary(p => p.Id);

        return ServiceResult<PagedResult<JobAdvertisementListItemDto>>.Success(new PagedResult<JobAdvertisementListItemDto>
        {
            Items = page.Items.Select(a => a.ToListItemDto(
                officeName: officeNamesById.GetValueOrDefault(a.OfficeId),
                suggestedCategoryName: a.SuggestedCategoryId.HasValue ? suggestedCategoryNamesById.GetValueOrDefault(a.SuggestedCategoryId.Value) : null,
                package: a.JobAdvertisementPackageId.HasValue ? packagesById.GetValueOrDefault(a.JobAdvertisementPackageId.Value) : null)).ToList(),
            PageIndex = page.PageIndex,
            PageSize = page.PageSize,
            TotalCount = page.TotalCount,
        });
    }

    public async Task<ServiceResult<JobAdvertisementDto>> GetMineByIdAsync(Guid userId, Guid id, CancellationToken ct = default)
    {
        var (ad, error) = await LoadMineAsync(userId, id, ct);
        if (error is not null) return ServiceResult<JobAdvertisementDto>.NotFound(error);

        var payment = await uow.Repository<AdvertisementPayment>().FindAsync(p => p.JobAdvertisementId == ad!.Id, ct: ct);
        var office = await uow.Repository<EmploymentOffice>().FindAsync(o => o.Id == ad!.OfficeId, ct: ct);
        var suggestedCategoryName = await GetCategoryNameAsync(ad!.SuggestedCategoryId, ct);
        var package = await LoadPackageAsync(ad.JobAdvertisementPackageId, ct);
        return ServiceResult<JobAdvertisementDto>.Success(
            ad.ToDto(payment, officeName: office?.ArName ?? office?.Name, suggestedCategoryName: suggestedCategoryName,
                package: package, officePaymentContactPhone: office?.PaymentContactPhone));
    }

    public async Task<ServiceResult<JobAdvertisementDto>> CreateAsync(Guid userId, CreateJobAdvertisementDto dto, CancellationToken ct = default)
    {
        var employer = await uow.Repository<Employer>().FindAsync(e => e.UserId == userId, ct: ct);
        if (employer is null) return ServiceResult<JobAdvertisementDto>.NotFound("مفيش حساب صاحب عمل مربوط بالمستخدم ده.");

        // Can't even start a draft ad until the employer has at least applied to the specific
        // office it would post through (confirmed 2026-11-24: an employer may be approved at
        // several offices, and picks which one per ad) — SubmitForReviewAsync still separately
        // requires that office's VerificationStatus.Approved before the ad can go to its review
        // queue; this is the earlier gate.
        var officeApplication = await uow.Repository<EmployerOfficeApplication>().FindAsync(
            a => a.EmployerId == employer.Id && a.OfficeId == dto.OfficeId, ct: ct);
        if (officeApplication is null)
            return ServiceResult<JobAdvertisementDto>.Forbidden("أكمل ملف الشركة وتقدّم لهذا المكتب قبل نشر إعلانات وظائف من خلاله.");

        var suggestedCategory = await ValidateSuggestedCategoryAsync(dto.SuggestedCategoryId, ct);
        if (suggestedCategory.Error is not null) return ServiceResult<JobAdvertisementDto>.Invalid(suggestedCategory.Error);

        // Confirmed 2026-11-30: the employer picks the package themselves at creation — not the
        // office at payment-confirm time (JobAdvertisement.JobAdvertisementPackageId's doc comment).
        var package = await uow.Repository<JobAdvertisementPackage>().FindAsync(
            p => p.Id == dto.JobAdvertisementPackageId && p.OfficeId == dto.OfficeId, ct: ct);
        if (package is null) return ServiceResult<JobAdvertisementDto>.NotFound("الباقة غير موجودة.");
        if (!package.IsActive) return ServiceResult<JobAdvertisementDto>.Invalid("هذه الباقة متوقفة ولا يمكن استخدامها حاليًا.");

        var ad = new JobAdvertisement { Id = Guid.NewGuid(), OfficeId = dto.OfficeId, EmployerId = employer.Id }.ApplyFrom(dto);
        ad.CvViewLimit = package.CvViewLimit;
        await uow.Repository<JobAdvertisement>().AddAsync(ad, ct);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobAdvertisementDto>.Success(ad.ToDto(suggestedCategoryName: suggestedCategory.Category?.Name, package: package));
    }

    public async Task<ServiceResult<JobAdvertisementDto>> UpdateAsync(Guid userId, Guid id, UpdateJobAdvertisementDto dto, CancellationToken ct = default)
    {
        var (ad, error) = await LoadMineAsync(userId, id, ct);
        if (error is not null) return ServiceResult<JobAdvertisementDto>.NotFound(error);

        // API_DOCUMENTATION.md §3.6: edit is allowed on Draft, Rejected, or a live Published ad.
        if (ad!.Status is not (JobAdvertisementStatus.Draft or JobAdvertisementStatus.Rejected or JobAdvertisementStatus.Published))
            return ServiceResult<JobAdvertisementDto>.Conflict("الإعلان ده مينفعش يتعدّل في حالته الحالية.");

        var suggestedCategory = await ValidateSuggestedCategoryAsync(dto.SuggestedCategoryId, ct);
        if (suggestedCategory.Error is not null) return ServiceResult<JobAdvertisementDto>.Invalid(suggestedCategory.Error);

        // Confirmed 2026-11-30: the employer can still change their package while editing a
        // Draft/Rejected ad (or a live Published one, which demotes back to UnderReview below).
        var package = await uow.Repository<JobAdvertisementPackage>().FindAsync(
            p => p.Id == dto.JobAdvertisementPackageId && p.OfficeId == ad.OfficeId, ct: ct);
        if (package is null) return ServiceResult<JobAdvertisementDto>.NotFound("الباقة غير موجودة.");
        if (!package.IsActive) return ServiceResult<JobAdvertisementDto>.Invalid("هذه الباقة متوقفة ولا يمكن استخدامها حاليًا.");

        ad.ApplyFrom(dto);
        ad.CvViewLimit = package.CvViewLimit;

        // WORKFLOWS_AND_STATE_MACHINES.md §5: editing a live ad sends it back for re-approval
        // without touching PublishedAt/ExpiresAt; editing a Rejected ad clears the rejection and
        // returns it to Draft (the diagram's "Rejected -> Draft: Employer edits" edge) so the
        // normal Draft -> SubmittedForReview submit action applies next.
        if (ad.Status == JobAdvertisementStatus.Published)
        {
            ad.Status = JobAdvertisementStatus.UnderReview;
            await notificationService.CreateForAllOfficeStaffAsync(
                ad.OfficeId, "JobAdvertisement.ReSubmitted",
                $"تم تعديل إعلان منشور \"{ad.Title}\" — محتاج مراجعة تاني.", nameof(JobAdvertisement), ad.Id, ct);
        }
        else if (ad.Status == JobAdvertisementStatus.Rejected)
        {
            ad.Status = JobAdvertisementStatus.Draft;
            ad.RejectionReason = null;
        }

        uow.Repository<JobAdvertisement>().Update(ad);
        await uow.SaveChangesAsync(ct);

        var payment = await uow.Repository<AdvertisementPayment>().FindAsync(p => p.JobAdvertisementId == ad.Id, ct: ct);
        return ServiceResult<JobAdvertisementDto>.Success(
            ad.ToDto(payment, suggestedCategoryName: suggestedCategory.Category?.Name, package: package));
    }

    public async Task<ServiceResult<JobAdvertisementDto>> SubmitForReviewAsync(Guid userId, Guid id, CancellationToken ct = default)
    {
        var employer = await uow.Repository<Employer>().FindAsync(e => e.UserId == userId, ct: ct);
        if (employer is null) return ServiceResult<JobAdvertisementDto>.NotFound("مفيش حساب صاحب عمل مربوط بالمستخدم ده.");

        var ad = await uow.Repository<JobAdvertisement>().FindAsync(a => a.Id == id && a.EmployerId == employer.Id, ct: ct);
        if (ad is null) return ServiceResult<JobAdvertisementDto>.NotFound("الإعلان ده مش موجود.");

        if (ad.Status != JobAdvertisementStatus.Draft)
            return ServiceResult<JobAdvertisementDto>.Conflict("التقديم للمراجعة بيكون بس للإعلان اللي لسه مسودة.");

        // WORKFLOWS_AND_STATE_MACHINES.md §5 transition table row 1 — checked against this specific
        // ad's own office (confirmed 2026-11-24: an employer may be Approved at one office and not
        // another), not a single employer-wide status.
        var officeApplication = await uow.Repository<EmployerOfficeApplication>().FindAsync(
            a => a.EmployerId == employer.Id && a.OfficeId == ad.OfficeId, ct: ct);
        if (officeApplication is null
            || officeApplication.VerificationStatus != EmployerVerificationStatus.Approved
            || officeApplication.CooperationStatus != EmployerCooperationStatus.Active)
            return ServiceResult<JobAdvertisementDto>.Forbidden("لازم شركتك تكون متوافق عليها والتعاون شغال قبل ما تنشر إعلانات.");

        ad.Status = JobAdvertisementStatus.SubmittedForReview;
        ad.SubmittedAt = DateTime.UtcNow;
        uow.Repository<JobAdvertisement>().Update(ad);

        await notificationService.CreateForAllOfficeStaffAsync(
            ad.OfficeId, "JobAdvertisement.Submitted",
            $"إعلان وظيفي جديد قُدّم للمراجعة: \"{ad.Title}\".", nameof(JobAdvertisement), ad.Id, ct);

        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobAdvertisementDto>.Success(ad.ToDto(package: await LoadPackageAsync(ad.JobAdvertisementPackageId, ct)));
    }

    public async Task<ServiceResult<JobAdvertisementDto>> CloseAsync(Guid userId, Guid id, CancellationToken ct = default)
    {
        var (ad, error) = await LoadMineAsync(userId, id, ct);
        if (error is not null) return ServiceResult<JobAdvertisementDto>.NotFound(error);

        if (ad!.Status != JobAdvertisementStatus.Published)
            return ServiceResult<JobAdvertisementDto>.Conflict("الإغلاق بيكون بس للإعلان المنشور.");

        ad.Status = JobAdvertisementStatus.Closed;
        ad.ClosedAt = DateTime.UtcNow;
        uow.Repository<JobAdvertisement>().Update(ad);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobAdvertisementDto>.Success(ad.ToDto(package: await LoadPackageAsync(ad.JobAdvertisementPackageId, ct)));
    }

    public async Task<ServiceResult<JobAdvertisementDto>> RenewAsync(Guid userId, Guid id, CancellationToken ct = default)
    {
        var (ad, error) = await LoadMineAsync(userId, id, ct);
        if (error is not null) return ServiceResult<JobAdvertisementDto>.NotFound(error);

        // WORKFLOWS_AND_STATE_MACHINES.md §5 confirmed item 17: renewal always creates a new row,
        // pre-filled from the expired one, never an update to it — a fresh payment follows the
        // normal submit -> approve -> payment flow on this new row.
        if (ad!.Status != JobAdvertisementStatus.Expired)
            return ServiceResult<JobAdvertisementDto>.Conflict("التجديد بيكون بس للإعلان المنتهي.");

        var renewed = new JobAdvertisement
        {
            Id = Guid.NewGuid(),
            OfficeId = ad.OfficeId,
            EmployerId = ad.EmployerId,
            Title = ad.Title,
            Description = ad.Description,
            ExperienceRequirement = ad.ExperienceRequirement,
            WorkingHours = ad.WorkingHours,
            Address = ad.Address,
            Category = ad.Category,
            SuggestedCategoryId = ad.SuggestedCategoryId,
            Governorate = ad.Governorate,
            City = ad.City,
            EmploymentType = ad.EmploymentType,
            SalaryMin = ad.SalaryMin,
            SalaryMax = ad.SalaryMax,
            VacancyCount = ad.VacancyCount,
            // Confirmed 2026-12-02: these were missing from the original renewal copy — added
            // alongside Governorate above, same plain employer-entered fields as City/EmploymentType
            // (never office-assigned, so unlike CategoryId there's no reason to reset them).
            RequiredCareerLevel = ad.RequiredCareerLevel,
            RequiredDetailedCareerLevel = ad.RequiredDetailedCareerLevel,
            RequiredComputerSkills = ad.RequiredComputerSkills,
            RenewedFromAdvertisementId = ad.Id,
            // Confirmed 2026-11-30: carries over the same package the employer already picked —
            // they can change it via UpdateAsync before resubmitting if they want a different one.
            JobAdvertisementPackageId = ad.JobAdvertisementPackageId,
            CvViewLimit = ad.CvViewLimit,
        };
        await uow.Repository<JobAdvertisement>().AddAsync(renewed, ct);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobAdvertisementDto>.Success(
            renewed.ToDto(package: await LoadPackageAsync(renewed.JobAdvertisementPackageId, ct)));
    }

    private async Task<(JobAdvertisement? Ad, string? Error)> LoadMineAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var employer = await uow.Repository<Employer>().FindAsync(e => e.UserId == userId, ct: ct);
        if (employer is null) return (null, "مفيش حساب صاحب عمل مربوط بالمستخدم ده.");

        var ad = await uow.Repository<JobAdvertisement>().FindAsync(a => a.Id == id && a.EmployerId == employer.Id, ct: ct);
        return ad is null ? (null, "الإعلان ده مش موجود.") : (ad, null);
    }

    /// <summary>Confirmed 2026-11-30: when the employer picks an existing category from the
    /// search/autocomplete, it must actually be a real, active JobCategory — same "trust nothing
    /// from the client" discipline as every other reference id in this codebase.</summary>
    private async Task<(JobCategory? Category, string? Error)> ValidateSuggestedCategoryAsync(Guid? suggestedCategoryId, CancellationToken ct)
    {
        if (!suggestedCategoryId.HasValue) return (null, null);

        var category = await uow.Repository<JobCategory>().FindAsync(c => c.Id == suggestedCategoryId.Value && c.IsActive, ct: ct);
        return category is null ? (null, "التخصص ده مش موجود.") : (category, null);
    }

    private async Task<string?> GetCategoryNameAsync(Guid? categoryId, CancellationToken ct)
    {
        if (!categoryId.HasValue) return null;
        var category = await uow.Repository<JobCategory>().FindAsync(c => c.Id == categoryId.Value, ct: ct);
        return category?.Name;
    }

    private Task<JobAdvertisementPackage?> LoadPackageAsync(Guid? packageId, CancellationToken ct) =>
        packageId.HasValue
            ? uow.Repository<JobAdvertisementPackage>().FindAsync(p => p.Id == packageId.Value, ct: ct)
            : Task.FromResult<JobAdvertisementPackage?>(null);
}
