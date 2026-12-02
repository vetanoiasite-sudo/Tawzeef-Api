using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.JobAdvertisements;

/// <summary>DATABASE_DOCUMENTATION.md §7.1's proposed JobCategory lookup table, now confirmed and
/// built. Confirmed 2026-12-02: a fixed seeded list (JobCategorySeed) — the employer picks
/// <see cref="JobAdvertisement.CategoryId"/> from it, the office may correct it during review, and
/// nobody creates or suggests new rows anymore.</summary>
public class JobCategory : IEntity
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
