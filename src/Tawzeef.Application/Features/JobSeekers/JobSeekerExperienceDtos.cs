using System.ComponentModel.DataAnnotations;

namespace Tawzeef.Application.Features.JobSeekers;

public class CreateJobSeekerExperienceDto
{
    [Required(ErrorMessage = "اسم الشركة مطلوب."), MaxLength(200, ErrorMessage = "اسم الشركة طويل أكتر من اللازم.")]
    public string CompanyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "المسمى الوظيفي مطلوب."), MaxLength(200, ErrorMessage = "المسمى الوظيفي طويل أكتر من اللازم.")]
    public string JobTitle { get; set; } = string.Empty;

    [MaxLength(2000, ErrorMessage = "المسؤوليات طويلة أكتر من اللازم.")]
    public string? Responsibilities { get; set; }

    // Nullable + [Required] so a missing start date is rejected instead of binding to 0001-01-01
    // (which inflated years of experience in JobMatchCalculator).
    [Required(ErrorMessage = "تاريخ البداية مطلوب.")]
    public DateOnly? StartDate { get; set; }

    /// <summary>Null = still working here (confirmed 2026-12-03).</summary>
    public DateOnly? EndDate { get; set; }
}

/// <summary>Full-replace PUT, same convention as every other profile-update DTO in this
/// codebase.</summary>
public class UpdateJobSeekerExperienceDto : CreateJobSeekerExperienceDto;

public class JobSeekerExperienceDto
{
    public Guid Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string? Responsibilities { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}
