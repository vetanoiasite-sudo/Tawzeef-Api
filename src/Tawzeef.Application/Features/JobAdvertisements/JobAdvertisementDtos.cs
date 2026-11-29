using System.ComponentModel.DataAnnotations;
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

    [MaxLength(100, ErrorMessage = "اسم المدينة طويل أكتر من اللازم.")]
    public string? City { get; set; }

    public EmploymentType? EmploymentType { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public int VacancyCount { get; set; } = 1;
}

/// <summary>Full-replace PUT, same convention as every other profile-update DTO in this
/// codebase — the frontend form must pre-populate every field as defaultValues.</summary>
public class UpdateJobAdvertisementDto : CreateJobAdvertisementDto;

public class JobAdvertisementReasonDto
{
    [Required(ErrorMessage = "السبب مطلوب."), MaxLength(1000, ErrorMessage = "السبب طويل أكتر من اللازم.")]
    public string Reason { get; set; } = string.Empty;
}

/// <summary>peppy-greeting-lighthouse.md's plan — the office picks one of its own packages
/// instead of typing an amount; price/currency/duration/CV limit all come from that package.</summary>
public class ConfirmAdvertisementPaymentDto
{
    [Required(ErrorMessage = "لازم تحدد الباقة.")]
    public Guid JobAdvertisementPackageId { get; set; }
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

    public string Status { get; set; } = string.Empty;
    public int VacancyCount { get; set; }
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

    public string? City { get; set; }
    public string? EmploymentType { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public int VacancyCount { get; set; }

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

    /// <summary>Snapshotted from the package chosen at payment time — null means either not yet
    /// paid, or paid against a package with no CV cap (unlimited). See JobAdvertisement.CvViewLimit.</summary>
    public int? CvViewLimit { get; set; }
    public int CvViewsUsed { get; set; }
}

public class JobAdvertisementQueryDto
{
    public JobAdvertisementStatus? Status { get; set; }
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
