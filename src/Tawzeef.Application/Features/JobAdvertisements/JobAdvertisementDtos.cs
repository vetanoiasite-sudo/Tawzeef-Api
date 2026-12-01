using System.ComponentModel.DataAnnotations;
using Tawzeef.Application.Features.JobAdvertisementPackages;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.JobAdvertisements;

public class CreateJobAdvertisementDto
{
    /// <summary>Which of the employer's own Approved offices this ad posts through — required
    /// since an employer may now be approved at several offices (confirmed 2026-11-24,
    /// EmployerOfficeApplication's doc comment); a single-office employer still has to pass their
    /// one office's id, the frontend just doesn't need to show a picker for it.</summary>
    [Required(ErrorMessage = "لازم تحدد المكتب.")]
    public Guid OfficeId { get; set; }

    /// <summary>Confirmed 2026-11-30: the employer picks the package themselves while filling in
    /// the ad's own details — not the office at payment-confirm time (reversed from how this used
    /// to work, same direction as the commercial-ads feature's own package-selection flow). Must
    /// belong to the chosen OfficeId and be IsActive (JobAdvertisementService.CreateAsync).</summary>
    [Required(ErrorMessage = "لازم تختار باقة.")]
    public Guid JobAdvertisementPackageId { get; set; }

    [Required(ErrorMessage = "عنوان الوظيفة مطلوب."), MaxLength(200, ErrorMessage = "عنوان الوظيفة طويل أكتر من اللازم.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000, ErrorMessage = "وصف الوظيفة طويل أكتر من اللازم.")]
    public string? Description { get; set; }

    [MaxLength(200, ErrorMessage = "متطلبات الخبرة طويلة أكتر من اللازم.")]
    public string? ExperienceRequirement { get; set; }

    [MaxLength(100, ErrorMessage = "ساعات العمل طويلة أكتر من اللازم.")]
    public string? WorkingHours { get; set; }

    [MaxLength(300, ErrorMessage = "العنوان طويل أكتر من اللازم.")]
    public string? Address { get; set; }

    [MaxLength(100, ErrorMessage = "التخصص طويل أكتر من اللازم.")]
    public string? Category { get; set; }

    /// <summary>Confirmed 2026-11-30: set when the employer picked an existing JobCategory from the
    /// search/autocomplete — JobAdvertisement.SuggestedCategoryId's doc comment. Null means they
    /// typed something that didn't match anything (Category carries that free text).</summary>
    public Guid? SuggestedCategoryId { get; set; }

    [MaxLength(100, ErrorMessage = "اسم المحافظة طويل أكتر من اللازم.")]
    public string? Governorate { get; set; }

    [MaxLength(100, ErrorMessage = "اسم المدينة طويل أكتر من اللازم.")]
    public string? City { get; set; }

    public EmploymentType? EmploymentType { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public int VacancyCount { get; set; } = 1;

    public CareerLevel? RequiredCareerLevel { get; set; }
    public DetailedCareerLevel? RequiredDetailedCareerLevel { get; set; }
    public bool RequiredComputerSkills { get; set; }
}

/// <summary>Full-replace PUT, same convention as every other profile-update DTO in this
/// codebase — the frontend form must pre-populate every field as defaultValues.</summary>
public class UpdateJobAdvertisementDto : CreateJobAdvertisementDto;

public class JobAdvertisementReasonDto
{
    [Required(ErrorMessage = "السبب مطلوب."), MaxLength(1000, ErrorMessage = "السبب طويل أكتر من اللازم.")]
    public string Reason { get; set; } = string.Empty;
}

public class AdvertisementPaymentDto
{
    public Guid Id { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public DateTime? PaidAt { get; set; }

    /// <summary>A relative, authenticated API path (GET /api/office/accounts/payments/{id}/receipt)
    /// — the same "ordinary authenticated GET, re-checked every call" pattern as every other
    /// private file in this app. Always set once a payment exists (the receipt is required).</summary>
    public string ReceiptUrl { get; set; } = string.Empty;
}

public class JobAdvertisementListItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? City { get; set; }

    /// <summary>The employer's own free-text suggestion at creation time — never authoritative.</summary>
    public string? Category { get; set; }

    /// <summary>The office-assigned real category's name, once set — null until the office assigns
    /// one during review (JobAdvertisement.CategoryId's doc comment).</summary>
    public string? CategoryName { get; set; }

    /// <summary>What the employer picked from the search/autocomplete when it matched an existing
    /// category — lets the office review queue show "already picked, just confirm" at a glance.</summary>
    public Guid? SuggestedCategoryId { get; set; }
    public string? SuggestedCategoryName { get; set; }

    public string Status { get; set; } = string.Empty;
    public int VacancyCount { get; set; }
    public string? RequiredCareerLevel { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Only populated on the office review queue — the employer's own list already knows
    /// whose ads they are.</summary>
    public string? EmployerDisplayName { get; set; }

    /// <summary>Which of the employer's offices this ad posts through — shown on the employer's own
    /// list now that an employer may post through several (confirmed 2026-11-24).</summary>
    public Guid OfficeId { get; set; }
    public string? OfficeName { get; set; }

    /// <summary>The package the employer picked at creation — present from Draft onward, independent
    /// of approval/payment status (confirmed 2026-11-30: the employer chooses, not the office).</summary>
    public JobAdvertisementPackageDto? Package { get; set; }
}

public class JobAdvertisementDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ExperienceRequirement { get; set; }
    public string? WorkingHours { get; set; }
    public string? Address { get; set; }

    /// <summary>The employer's own free-text suggestion at creation time — never authoritative.</summary>
    public string? Category { get; set; }

    /// <summary>The office-assigned real category's id/name, once set — null until the office
    /// assigns one during review. Approval is blocked until this is set
    /// (JobAdvertisementReviewService.ApproveAsync).</summary>
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }

    /// <summary>What the employer picked from the search/autocomplete when it matched an existing
    /// category — the office review screen pre-fills its assignment picker from this and shows a
    /// "already matched, just confirm" badge; null means a genuinely new suggestion (see Category).</summary>
    public Guid? SuggestedCategoryId { get; set; }
    public string? SuggestedCategoryName { get; set; }

    public string? Governorate { get; set; }
    public string? City { get; set; }
    public string? EmploymentType { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public int VacancyCount { get; set; }

    public string? RequiredCareerLevel { get; set; }
    public string? RequiredDetailedCareerLevel { get; set; }
    public bool RequiredComputerSkills { get; set; }

    public string Status { get; set; } = string.Empty;
    public DateTime? SubmittedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Which of the employer's offices this ad posts through — shown now that an employer
    /// may post through several (confirmed 2026-11-24).</summary>
    public Guid OfficeId { get; set; }
    public string? OfficeName { get; set; }
    public DateTime? ClosedAt { get; set; }
    public Guid? RenewedFromAdvertisementId { get; set; }

    public string? EmployerDisplayName { get; set; }
    public AdvertisementPaymentDto? Payment { get; set; }

    /// <summary>EmploymentOffice.PaymentContactPhone's doc comment — lets the employer's own ad
    /// detail page show who to pay while the ad is published but payment isn't confirmed yet, not
    /// just in the one-time approval notification.</summary>
    public string? OfficePaymentContactPhone { get; set; }

    /// <summary>The package the employer picked at creation — present from Draft onward,
    /// independent of approval/payment status.</summary>
    public JobAdvertisementPackageDto? Package { get; set; }

    /// <summary>Snapshotted from Package.CvViewLimit at creation time (confirmed 2026-11-30 — no
    /// longer at payment time) — null means unlimited. See JobAdvertisement.CvViewLimit.</summary>
    public int? CvViewLimit { get; set; }
    public int CvViewsUsed { get; set; }
}

public class JobAdvertisementQueryDto
{
    public JobAdvertisementStatus? Status { get; set; }

    /// <summary>Confirmed 2026-11-30: the office dashboard's "awaiting payment" stat — Published ads
    /// with no Paid AdvertisementPayment yet (replaces the old ApprovedAwaitingPayment status
    /// filter, now that approval publishes directly). Combine with Status=Published.</summary>
    public bool? AwaitingPaymentOnly { get; set; }

    public int PageIndex { get; set; }
    public int PageSize { get; set; } = 20;
}

public class JobCategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}

/// <summary>Exactly one of the two must be provided — IJobAdvertisementReviewService.AssignCategoryAsync's
/// doc comment.</summary>
public class AssignJobCategoryDto
{
    public Guid? ExistingCategoryId { get; set; }

    [MaxLength(100, ErrorMessage = "اسم التخصص طويل أكتر من اللازم.")]
    public string? NewCategoryName { get; set; }
}
