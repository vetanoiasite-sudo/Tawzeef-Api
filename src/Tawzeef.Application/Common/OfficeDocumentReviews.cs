using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.Offices;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Common;

/// <summary>Per-office document decisions (DocumentOfficeReview's doc comment) — shared by the job
/// seeker and employer review services so both work exactly the same way.</summary>
public static class OfficeDocumentReviews
{
    /// <summary>This office's own decision for each of the given documents (missing = Pending).</summary>
    public static async Task<Dictionary<Guid, DocumentOfficeReview>> ForOfficeAsync(
        IUnitOfWork uow, Guid officeId, IEnumerable<Guid> documentIds, CancellationToken ct)
    {
        var ids = documentIds.Distinct().ToList();
        if (ids.Count == 0) return [];
        return (await uow.Repository<DocumentOfficeReview>().ListAsync(r => r.OfficeId == officeId && ids.Contains(r.DocumentId), ct: ct))
            .ToDictionary(r => r.DocumentId);
    }

    public static DocumentReviewStatus StatusIn(Dictionary<Guid, DocumentOfficeReview> reviews, Guid documentId) =>
        reviews.TryGetValue(documentId, out var r) ? r.ReviewStatus : DocumentReviewStatus.Pending;

    /// <summary>Records this office's decision (insert or update — not saved yet) and returns the
    /// owner-facing summary across ALL offices including this pending change: Rejected if any
    /// office rejected it (with that rejection's reason), otherwise Approved if any office approved
    /// it, otherwise Pending.</summary>
    public static async Task<(DocumentReviewStatus Status, string? Reason)> RecordAsync(
        IUnitOfWork uow, Guid documentId, Guid officeId, DocumentReviewStatus status, string? reason, Guid reviewerId, CancellationToken ct)
    {
        var all = (await uow.Repository<DocumentOfficeReview>().ListAsync(r => r.DocumentId == documentId, ct: ct)).ToList();
        var mine = all.FirstOrDefault(r => r.OfficeId == officeId);
        if (mine is null)
        {
            mine = new DocumentOfficeReview { Id = Guid.NewGuid(), DocumentId = documentId, OfficeId = officeId };
            await uow.Repository<DocumentOfficeReview>().AddAsync(mine, ct);
            all.Add(mine);
        }
        else
        {
            uow.Repository<DocumentOfficeReview>().Update(mine);
        }

        mine.ReviewStatus = status;
        mine.RejectionReason = status == DocumentReviewStatus.Rejected ? reason : null;
        mine.ReviewedBy = reviewerId;
        mine.ReviewedAt = DateTime.UtcNow;

        var latestRejection = all.Where(r => r.ReviewStatus == DocumentReviewStatus.Rejected).MaxBy(r => r.ReviewedAt);
        if (latestRejection is not null) return (DocumentReviewStatus.Rejected, latestRejection.RejectionReason);
        return all.Any(r => r.ReviewStatus == DocumentReviewStatus.Approved)
            ? (DocumentReviewStatus.Approved, null)
            : (DocumentReviewStatus.Pending, null);
    }
}
