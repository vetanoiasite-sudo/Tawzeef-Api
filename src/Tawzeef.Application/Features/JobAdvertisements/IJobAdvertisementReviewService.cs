using Tawzeef.Application.Common;
using Tawzeef.Domain.Common;

namespace Tawzeef.Application.Features.JobAdvertisements;

/// <summary>Office review queue + manual payment confirmation — API_DOCUMENTATION.md §3.6's
/// /api/office/job-advertisements routes.</summary>
public interface IJobAdvertisementReviewService
{
    Task<ServiceResult<PagedResult<JobAdvertisementListItemDto>>> ListQueueAsync(Guid officeId, JobAdvertisementQueryDto query, CancellationToken ct = default);
    Task<ServiceResult<JobAdvertisementDto>> GetByIdAsync(Guid officeId, Guid id, CancellationToken ct = default, bool startReview = true);

    /// <summary>Office-side correction of an ad's own fields — e.g. a typo the employer got
    /// wrong. Unlike the employer's own JobAdvertisementService.UpdateAsync, this does NOT demote
    /// a Published ad back to UnderReview: the office fixing its own already-approved listing
    /// doesn't need to re-approve itself. Category + requirements go through the same
    /// JobAdvertisementRequirements validation as the employer's own edit.</summary>
    Task<ServiceResult<JobAdvertisementDto>> UpdateAsync(
        Guid officeId, Guid id, UpdateJobAdvertisementDto dto, CancellationToken ct = default);

    /// <summary>All active categories, for the office's assignment dropdown and the public search
    /// filter — DisplayOrder then Name. Not office-scoped: categories are platform-wide.</summary>
    Task<ServiceResult<List<JobCategoryDto>>> ListCategoriesAsync(CancellationToken ct = default);

    /// <summary>Confirmed 2026-12-02: the office corrects the employer's category (and required job
    /// title) from the fixed list only — same rules as the employer's own pick
    /// (JobAdvertisementRequirements); no new categories are ever created here.</summary>
    Task<ServiceResult<JobAdvertisementDto>> AssignCategoryAsync(
        Guid officeId, Guid id, AssignJobCategoryDto dto, CancellationToken ct = default);

    Task<ServiceResult<JobAdvertisementDto>> ApproveAsync(Guid officeId, Guid reviewerId, Guid id, CancellationToken ct = default);
    Task<ServiceResult<JobAdvertisementDto>> RejectAsync(Guid officeId, Guid reviewerId, Guid id, string reason, CancellationToken ct = default);
    Task<ServiceResult<JobAdvertisementDto>> PauseAsync(Guid officeId, Guid id, CancellationToken ct = default);
    Task<ServiceResult<JobAdvertisementDto>> ResumeAsync(Guid officeId, Guid id, CancellationToken ct = default);
    /// <summary>The receipt photo is required (2026-11-25 product decision) — a payment can't be
    /// confirmed without one. No package parameter (confirmed 2026-11-30): the employer already
    /// picked the package at ad-creation time, and the ad must already be Published (ApproveAsync
    /// sets that directly now) — this call only records the payment and unlocks contact info/CV.</summary>
    Task<ServiceResult<JobAdvertisementDto>> ConfirmPaymentAsync(
        Guid officeId, Guid reviewerId, Guid id,
        Stream receiptContent, string receiptFileName, string receiptContentType, long receiptFileSizeBytes,
        CancellationToken ct = default);
}
