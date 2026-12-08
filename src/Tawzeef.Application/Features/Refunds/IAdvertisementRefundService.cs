using Tawzeef.Application.Common;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.Refunds;

public interface IAdvertisementRefundService
{
    /// <summary>Refunds a paid job ad (all or part) with the transfer image, then closes the ad.</summary>
    Task<ServiceResult<RefundDto>> RefundJobAdAsync(
        Guid officeId, Guid userId, Guid adId, RefundInputDto input,
        Stream receiptContent, string receiptFileName, string receiptContentType, long receiptFileSizeBytes,
        CancellationToken ct = default);

    /// <summary>Same for a paid commercial ad.</summary>
    Task<ServiceResult<RefundDto>> RefundCommercialAdAsync(
        Guid officeId, Guid userId, Guid adId, RefundInputDto input,
        Stream receiptContent, string receiptFileName, string receiptContentType, long receiptFileSizeBytes,
        CancellationToken ct = default);

    /// <summary>The refund made against these payments, keyed by payment id.</summary>
    Task<Dictionary<Guid, RefundDto>> LoadForPaymentsAsync(AdvertisementKind kind, IReadOnlyCollection<Guid> paymentIds, CancellationToken ct = default);

    /// <summary>The ads (of the given kind) among these ids that have been refunded.</summary>
    Task<HashSet<Guid>> LoadRefundedAdIdsAsync(AdvertisementKind kind, IReadOnlyCollection<Guid> adIds, CancellationToken ct = default);

    Task<ServiceResult<RefundReceiptFileDto>> GetReceiptAsync(Guid officeId, Guid refundId, AdvertisementKind? kind, CancellationToken ct = default);
}
