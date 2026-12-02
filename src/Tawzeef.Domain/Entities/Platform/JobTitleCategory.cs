using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.Platform;

/// <summary>A broad job-title category (e.g. "البرمجة وتكنولوجيا المعلومات") grouping specific
/// JobTitleOption rows — same reasoning and pattern as Governorate/City: reference data seeded
/// once by DbInitializer from JobTitleSeed, nothing in the app lets anyone add/edit a row through
/// the UI.</summary>
public class JobTitleCategory : IEntity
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
