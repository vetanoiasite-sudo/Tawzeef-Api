using Tawzeef.Application.Features.JobAdvertisementPackages;
using Tawzeef.Domain.Entities.JobAdvertisements;

namespace Tawzeef.Application.Features.JobAdvertisements;

internal static class JobAdvertisementMapping
{
    public static JobAdvertisement ApplyFrom(this JobAdvertisement ad, CreateJobAdvertisementDto dto)
    {
        ad.JobAdvertisementPackageId = dto.JobAdvertisementPackageId;
        ad.Title = dto.Title.Trim();
        ad.Description = dto.Description?.Trim();
        ad.ExperienceRequirement = dto.ExperienceRequirement?.Trim();
        ad.WorkingHours = dto.WorkingHours?.Trim();
        ad.Address = dto.Address?.Trim();
        ad.Category = dto.Category?.Trim();
        ad.SuggestedCategoryId = dto.SuggestedCategoryId;
        ad.Governorate = dto.Governorate?.Trim();
        ad.City = dto.City?.Trim();
        ad.EmploymentType = dto.EmploymentType;
        ad.SalaryMin = dto.SalaryMin;
        ad.SalaryMax = dto.SalaryMax;
        ad.VacancyCount = dto.VacancyCount <= 0 ? 1 : dto.VacancyCount;
        ad.RequiredCareerLevel = dto.RequiredCareerLevel;
        ad.RequiredDetailedCareerLevel = dto.RequiredDetailedCareerLevel;
        ad.RequiredComputerSkills = dto.RequiredComputerSkills;
        return ad;
    }

    public static JobAdvertisementListItemDto ToListItemDto(
        this JobAdvertisement ad, string? employerDisplayName = null, string? categoryName = null,
        string? officeName = null, string? suggestedCategoryName = null, JobAdvertisementPackage? package = null) => new()
    {
        Id = ad.Id,
        Title = ad.Title,
        City = ad.City,
        Category = ad.Category,
        CategoryName = categoryName,
        SuggestedCategoryId = ad.SuggestedCategoryId,
        SuggestedCategoryName = suggestedCategoryName,
        Status = ad.Status.ToString(),
        VacancyCount = ad.VacancyCount,
        RequiredCareerLevel = ad.RequiredCareerLevel?.ToString(),
        SubmittedAt = ad.SubmittedAt,
        PublishedAt = ad.PublishedAt,
        ExpiresAt = ad.ExpiresAt,
        EmployerDisplayName = employerDisplayName,
        OfficeId = ad.OfficeId,
        OfficeName = officeName,
        Package = package?.ToDto(),
    };

    public static JobAdvertisementDto ToDto(
        this JobAdvertisement ad, AdvertisementPayment? payment = null, string? employerDisplayName = null,
        string? categoryName = null, string? officeName = null, string? suggestedCategoryName = null,
        JobAdvertisementPackage? package = null, string? officePaymentContactPhone = null) => new()
    {
        Id = ad.Id,
        Title = ad.Title,
        Description = ad.Description,
        ExperienceRequirement = ad.ExperienceRequirement,
        WorkingHours = ad.WorkingHours,
        Address = ad.Address,
        Category = ad.Category,
        CategoryId = ad.CategoryId,
        CategoryName = categoryName,
        SuggestedCategoryId = ad.SuggestedCategoryId,
        SuggestedCategoryName = suggestedCategoryName,
        Governorate = ad.Governorate,
        City = ad.City,
        EmploymentType = ad.EmploymentType?.ToString(),
        SalaryMin = ad.SalaryMin,
        SalaryMax = ad.SalaryMax,
        VacancyCount = ad.VacancyCount,
        RequiredCareerLevel = ad.RequiredCareerLevel?.ToString(),
        RequiredDetailedCareerLevel = ad.RequiredDetailedCareerLevel?.ToString(),
        RequiredComputerSkills = ad.RequiredComputerSkills,
        Status = ad.Status.ToString(),
        SubmittedAt = ad.SubmittedAt,
        ApprovedAt = ad.ApprovedAt,
        RejectionReason = ad.RejectionReason,
        PublishedAt = ad.PublishedAt,
        ExpiresAt = ad.ExpiresAt,
        ClosedAt = ad.ClosedAt,
        RenewedFromAdvertisementId = ad.RenewedFromAdvertisementId,
        EmployerDisplayName = employerDisplayName,
        OfficeId = ad.OfficeId,
        OfficeName = officeName,
        Payment = payment?.ToDto(),
        Package = package?.ToDto(),
        CvViewLimit = ad.CvViewLimit,
        CvViewsUsed = ad.CvViewsUsed,
        OfficePaymentContactPhone = officePaymentContactPhone,
    };

    public static AdvertisementPaymentDto ToDto(this AdvertisementPayment p) => new()
    {
        Id = p.Id,
        PaymentStatus = p.PaymentStatus.ToString(),
        Amount = p.Amount,
        Currency = p.Currency,
        PaymentMethod = p.PaymentMethod,
        PaidAt = p.PaidAt,
        ReceiptUrl = $"/api/office/accounts/payments/{p.Id}/receipt",
    };
}
