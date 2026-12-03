using Tawzeef.Domain.Common;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Entities.Offices;

/// <summary>Confirmed 2026-12-03 (product owner): documents are uploaded once and shared by every
/// office the job seeker / company applied to, but EACH OFFICE REVIEWS THEM SEPARATELY — office A
/// rejecting a document no longer changes what office B decided. One row per (document, office).
/// DocumentId points at either a JobSeekerDocument or an EmployerDocument (both Guid-keyed).
/// The document's own ReviewStatus/RejectionReason columns are kept as the owner-facing summary
/// (OfficeDocumentReviews.Summarize).</summary>
public class DocumentOfficeReview : IEntity
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public Guid OfficeId { get; set; }

    public DocumentReviewStatus ReviewStatus { get; set; } = DocumentReviewStatus.Pending;
    public string? RejectionReason { get; set; }
    public Guid? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
