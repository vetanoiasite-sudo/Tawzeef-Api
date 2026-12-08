using Tawzeef.Application.Common;
using Tawzeef.Domain.Common;

namespace Tawzeef.Application.Features.CommercialAds;

public interface ICommercialAdReviewService
{
    Task<ServiceResult<PagedResult<CommercialAdListItemDto>>> ListQueueAsync(Guid officeId, CommercialAdQueryDto query, CancellationToken ct = default);
    Task<ServiceResult<CommercialAdDto>> GetByIdAsync(Guid officeId, Guid id, CancellationToken ct = default, bool startReview = true);

    Task<ServiceResult<CommercialAdDto>> ApproveAsync(Guid officeId, Guid reviewerId, Guid id, CancellationToken ct = default);
    Task<ServiceResult<CommercialAdDto>> RejectAsync(Guid officeId, Guid reviewerId, Guid id, string reason, CancellationToken ct = default);

    Task<ServiceResult<CommercialAdDto>> PauseAsync(Guid officeId, Guid id, CancellationToken ct = default);
    Task<ServiceResult<CommercialAdDto>> ResumeAsync(Guid officeId, Guid id, CancellationToken ct = default);

    /// <summary>Confirmed 2026-11-30: no package choice here anymore — the advertiser already
    /// picked one at creation (CommercialAd.CommercialAdPackageId), this just records the payment
    /// against it and publishes.</summary>
    Task<ServiceResult<CommercialAdDto>> ConfirmPaymentAsync(
        Guid officeId, Guid reviewerId, Guid id,
        Stream receiptContent, string receiptFileName, string receiptContentType, long receiptFileSizeBytes,
        CancellationToken ct = default);

    /// <summary>The CommercialAdPaymentDto.ReceiptUrl endpoint's backing call — mirrors
    /// AccountsService.GetReceiptAsync's own shape, scoped to this one ad's payment instead of the
    /// office's whole accounts ledger (CommercialAdPayment isn't part of that module —
    /// peppy-greeting-lighthouse.md's plan never asked for one).</summary>
    Task<ServiceResult<CommercialAdReceiptFileDto>> GetReceiptAsync(Guid officeId, Guid paymentId, CancellationToken ct = default);

    Task<CommercialAdImageFileDto?> GetImageAsync(Guid officeId, Guid id, CancellationToken ct = default);
}
