using Microsoft.Extensions.Configuration;
using Tawzeef.Application.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.CommercialAds;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.Offices;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.Offices;

public class OfficeService(IUnitOfWork uow, IFileStorage fileStorage, IConfiguration configuration) : IOfficeService
{
    // Same confirmed decision as every other upload in this app (RBAC_PERMISSIONS.md §0 item 24),
    // restricted further to images only for a logo.
    private static readonly string[] LogoAllowedMimeTypes = ["image/jpeg", "image/png"];
    private const long DefaultMaxFileSizeBytes = 2 * 1024 * 1024;

    public async Task<ServiceResult<IReadOnlyList<OfficeDto>>> ListAsync(CancellationToken ct = default)
    {
        var offices = await uow.Repository<EmploymentOffice>().ListAsync(ct: ct);
        return ServiceResult<IReadOnlyList<OfficeDto>>.Success(offices.Select(o => o.ToDto()).ToList());
    }

    public async Task<ServiceResult<IReadOnlyList<PublicOfficeDto>>> ListPublicAsync(CancellationToken ct = default)
    {
        var offices = await uow.Repository<EmploymentOffice>().ListAsync(o => o.Status == OfficeStatus.Active, ct: ct);
        return ServiceResult<IReadOnlyList<PublicOfficeDto>>.Success(offices.Select(o => o.ToPublicDto()).ToList());
    }

    public async Task<ServiceResult<OfficeDto>> CreateAsync(CreateOfficeDto dto, CancellationToken ct = default)
    {
        var code = dto.Code.Trim().ToUpperInvariant();
        if (await uow.Repository<EmploymentOffice>().AnyAsync(o => o.Code == code, ct))
            return ServiceResult<OfficeDto>.Conflict($"كود المكتب \"{code}\" مستخدم قبل كده.");

        var office = dto.ToEntity();
        await uow.Repository<EmploymentOffice>().AddAsync(office, ct);

        await uow.Repository<JobAdvertisementPackage>().AddRangeAsync(DefaultJobAdvertisementPackages(office.Id), ct);
        await uow.Repository<CommercialAdPackage>().AddRangeAsync(DefaultCommercialAdPackages(office.Id), ct);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<OfficeDto>.Success(office.ToDto());
    }

    /// <summary>peppy-greeting-lighthouse.md's plan — seeded once per office at creation; the office
    /// can freely edit/deactivate these afterward via its own package-management screen. Prices are
    /// an initial suggestion, not a platform-enforced catalogue (packages are per-office).</summary>
    private static JobAdvertisementPackage[] DefaultJobAdvertisementPackages(Guid officeId) =>
    [
        new()
        {
            OfficeId = officeId, Level = 1, Name = "الباقة الأساسية",
            Price = 100m, Currency = "EGP", CvViewLimit = 15, DurationDays = 15,
        },
        new()
        {
            OfficeId = officeId, Level = 2, Name = "الباقة المتقدمة",
            Price = 200m, Currency = "EGP", CvViewLimit = 30, DurationDays = 20,
        },
        new()
        {
            OfficeId = officeId, Level = 3, Name = "الباقة المميزة",
            Price = 350m, Currency = "EGP", CvViewLimit = null, DurationDays = 30,
        },
    ];

    /// <summary>peppy-greeting-lighthouse.md's plan §2 — the 3 levels map to cumulative public
    /// placements (Common.CommercialAdPlacementRules): Level 1 shows in the jobs section only,
    /// Level 2 adds the home page, Level 3 adds the job-seeker pages too. Prices are an initial
    /// suggestion, fully editable from the office's own package-management screen afterward.</summary>
    private static CommercialAdPackage[] DefaultCommercialAdPackages(Guid officeId) =>
    [
        new()
        {
            OfficeId = officeId, Level = 1, Name = "أساسية — قسم الإعلانات",
            Price = 150m, Currency = "EGP", DurationDays = 15,
        },
        new()
        {
            OfficeId = officeId, Level = 2, Name = "متقدمة — + الصفحة الرئيسية",
            Price = 300m, Currency = "EGP", DurationDays = 20,
        },
        new()
        {
            OfficeId = officeId, Level = 3, Name = "مميزة — + صفحات الباحثين عن عمل",
            Price = 500m, Currency = "EGP", DurationDays = 30,
        },
    ];

    public async Task<ServiceResult<OfficeDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var office = await uow.Repository<EmploymentOffice>().GetByIdAsync(id, ct);
        if (office is null) return ServiceResult<OfficeDto>.NotFound("المكتب ده مش موجود.");

        return ServiceResult<OfficeDto>.Success(office.ToDto());
    }

    public async Task<ServiceResult<OfficeDto>> GetPublicByIdAsync(Guid id, CancellationToken ct = default)
    {
        var office = await uow.Repository<EmploymentOffice>().FindAsync(o => o.Id == id && o.Status == OfficeStatus.Active, ct: ct);
        if (office is null) return ServiceResult<OfficeDto>.NotFound("المكتب ده مش موجود.");

        return ServiceResult<OfficeDto>.Success(office.ToDto());
    }

    public async Task<ServiceResult<OfficeDto>> UpdateAsync(Guid id, UpdateOfficeDto dto, CancellationToken ct = default)
    {
        var office = await uow.Repository<EmploymentOffice>().GetByIdAsync(id, ct);
        if (office is null) return ServiceResult<OfficeDto>.NotFound("المكتب ده مش موجود.");

        office.Name = dto.Name.Trim();
        office.ArName = dto.ArName?.Trim();
        office.Address = dto.Address?.Trim();
        office.Governorate = dto.Governorate?.Trim();
        office.City = dto.City?.Trim();
        office.Phone = dto.Phone?.Trim();
        office.Email = dto.Email?.Trim();
        office.PaymentContactPhone = dto.PaymentContactPhone?.Trim();

        uow.Repository<EmploymentOffice>().Update(office);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<OfficeDto>.Success(office.ToDto());
    }

    public Task<ServiceResult<OfficeDto>> ActivateAsync(Guid id, CancellationToken ct = default) =>
        SetStatusAsync(id, OfficeStatus.Active, ct);

    public Task<ServiceResult<OfficeDto>> DeactivateAsync(Guid id, CancellationToken ct = default) =>
        SetStatusAsync(id, OfficeStatus.Inactive, ct);

    private async Task<ServiceResult<OfficeDto>> SetStatusAsync(Guid id, OfficeStatus status, CancellationToken ct)
    {
        var office = await uow.Repository<EmploymentOffice>().GetByIdAsync(id, ct);
        if (office is null) return ServiceResult<OfficeDto>.NotFound("المكتب ده مش موجود.");

        office.Status = status;
        uow.Repository<EmploymentOffice>().Update(office);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<OfficeDto>.Success(office.ToDto());
    }

    public async Task<ServiceResult<OfficePlatformStatsDto>> GetStatsAsync(CancellationToken ct = default)
    {
        var total = await uow.Repository<EmploymentOffice>().CountAsync(ct: ct);
        var active = await uow.Repository<EmploymentOffice>().CountAsync(o => o.Status == OfficeStatus.Active, ct);

        return ServiceResult<OfficePlatformStatsDto>.Success(new OfficePlatformStatsDto
        {
            TotalOfficesCount = total,
            ActiveOfficesCount = active,
            InactiveOfficesCount = total - active,
        });
    }

    public async Task<ServiceResult<OfficeDto>> UploadLogoAsync(
        Guid officeId, Stream content, string originalFileName, string contentType, long fileSizeBytes, CancellationToken ct = default)
    {
        var office = await uow.Repository<EmploymentOffice>().GetByIdAsync(officeId, ct);
        if (office is null) return ServiceResult<OfficeDto>.NotFound("المكتب ده مش موجود.");

        if (!LogoAllowedMimeTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase))
            return ServiceResult<OfficeDto>.Invalid("نوع الملف ده مش مدعوم — مسموح بس بـ JPG وPNG.");

        var maxSizeBytes = configuration.GetValue<long?>("Uploads:MaxFileSizeBytes") ?? DefaultMaxFileSizeBytes;
        if (fileSizeBytes <= 0 || fileSizeBytes > maxSizeBytes)
            return ServiceResult<OfficeDto>.Invalid($"حجم الملف كبير جدًا — الحد الأقصى {maxSizeBytes / (1024 * 1024)} ميجابايت.");

        var previousStorageKey = office.LogoStorageKey;

        office.LogoStorageKey = await fileStorage.SaveAsync(content, originalFileName, contentType, ct);
        office.LogoOriginalFileName = originalFileName;
        office.LogoContentType = contentType;
        uow.Repository<EmploymentOffice>().Update(office);
        await uow.SaveChangesAsync(ct);

        // Only delete the old file once the new one is safely saved and committed — never leave a
        // gap where a crash mid-upload loses the only logo on file.
        if (previousStorageKey is not null)
            await fileStorage.DeleteAsync(previousStorageKey, ct);

        return ServiceResult<OfficeDto>.Success(office.ToDto());
    }

    public async Task<OfficeLogoFileDto?> GetLogoFileAsync(Guid officeId, CancellationToken ct = default)
    {
        var office = await uow.Repository<EmploymentOffice>().FindAsync(o => o.Id == officeId, ct: ct);
        if (office?.LogoStorageKey is null) return null;

        var content = await fileStorage.OpenReadAsync(office.LogoStorageKey, ct);
        return new OfficeLogoFileDto
        {
            Content = content,
            FileName = office.LogoOriginalFileName ?? "logo",
            ContentType = office.LogoContentType ?? "application/octet-stream",
        };
    }
}
