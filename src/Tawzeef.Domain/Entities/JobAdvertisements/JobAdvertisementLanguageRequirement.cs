using Tawzeef.Domain.Common;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Entities.JobAdvertisements;

/// <summary>Confirmed 2026-12-02: one language a job ad requires, at a minimum level — each row is
/// its own condition in JobMatchCalculator. Replaced wholesale whenever the ad's requirements are
/// saved (JobAdvertisementRequirements).</summary>
public class JobAdvertisementLanguageRequirement : IEntity
{
    public Guid Id { get; set; }
    public Guid JobAdvertisementId { get; set; }

    public LanguageCode LanguageCode { get; set; }
    public LanguageProficiencyLevel MinLevel { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
