using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.Employers;

/// <summary>Who in the company did what (confirmed 2026-12-08) — shown to the employer. Append-only.</summary>
public class EmployerActivity : IEntity
{
    public Guid Id { get; set; }
    public Guid EmployerId { get; set; }
    public Guid UserId { get; set; }

    /// <summary>Short Arabic description, e.g. "نزّل إعلان \"محاسب\"".</summary>
    public string Action { get; set; } = string.Empty;
    public string? RelatedType { get; set; }
    public Guid? RelatedId { get; set; }
    public DateTime At { get; set; } = DateTime.UtcNow;

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
