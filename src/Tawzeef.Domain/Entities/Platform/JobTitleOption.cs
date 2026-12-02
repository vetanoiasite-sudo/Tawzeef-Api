using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.Platform;

/// <summary>A specific job title (e.g. "مطور واجهات أمامية") belonging to one JobTitleCategory —
/// same reasoning and pattern as City belonging to one Governorate. Reference data only, seeded
/// once by DbInitializer from JobTitleSeed.</summary>
public class JobTitleOption : IEntity
{
    public Guid Id { get; set; }

    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
