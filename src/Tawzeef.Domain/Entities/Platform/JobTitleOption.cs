using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.Platform;

/// <summary>A specific job title (e.g. "مطور واجهات أمامية") belonging to one JobCategory — same
/// reasoning and pattern as City belonging to one Governorate. Reference data only, seeded once by
/// DbInitializer from JobTitleSeed.
///
/// Confirmed 2026-12-02: this used to belong to a separate "JobTitleCategory" table, built without
/// noticing the pre-existing JobCategory lookup (used by job ads and JobSeekerProfile.
/// DesiredCategoryId) already covered the same sectors — two parallel near-duplicate taxonomies.
/// Merged into one: CategoryId now points at JobCategory, so a job seeker's job-title-category
/// pick at registration is literally their desired category too (JobSeekerProfileService's own
/// doc comment on DesiredCategoryId wiring).</summary>
public class JobTitleOption : IEntity
{
    public Guid Id { get; set; }

    /// <summary>FK to <see cref="Tawzeef.Domain.Entities.JobAdvertisements.JobCategory"/>.</summary>
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
