using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.JobSeekers;

/// <summary>Who did what to an office-registered worker and when (confirmed 2026-12-08: any
/// data-entry staff may edit a worker, "بس يكون عارف مين دخله"). Append-only.</summary>
public class DataEntryActivity : IEntity
{
    public Guid Id { get; set; }

    public Guid OfficeId { get; set; }
    public Guid JobSeekerId { get; set; }
    public Guid UserId { get; set; }

    /// <summary>A short Arabic description of the action, e.g. "سجّل العامل", "عدّل البيانات".</summary>
    public string Action { get; set; } = string.Empty;

    public DateTime At { get; set; } = DateTime.UtcNow;

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
