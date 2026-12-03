using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.JobSeekers;

/// <summary>A previous job the job seeker held, one row per position — self-reported, no office
/// review (same convention as JobSeekerLanguage/JobSeekerCourse).</summary>
public class JobSeekerExperience : IEntity
{
    public Guid Id { get; set; }
    public Guid JobSeekerId { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    /// <summary>Free text, not tied to any lookup (unlike the JobTitleCategory/JobTitleOption
    /// public lookup used elsewhere for picking a desired title).</summary>
    public string JobTitle { get; set; } = string.Empty;

    public string? Responsibilities { get; set; }

    public DateOnly StartDate { get; set; }
    /// <summary>Null = still working here (confirmed 2026-12-03).</summary>
    public DateOnly? EndDate { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
