using Tawzeef.Application.Common;
using Tawzeef.Application.Features.Refunds;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Tests.TestHelpers;

/// <summary>A refund service with no refunds anywhere — for review-service tests that don't touch
/// refunds (AdvertisementRefundServiceTests covers the real one).</summary>
public class NoRefundsService : IAdvertisementRefundService
{
    public Task<ServiceResult<RefundDto>> RefundJobAdAsync(Guid officeId, Guid userId, Guid adId, RefundInputDto input,
        Stream receiptContent, string receiptFileName, string receiptContentType, long receiptFileSizeBytes, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<ServiceResult<RefundDto>> RefundCommercialAdAsync(Guid officeId, Guid userId, Guid adId, RefundInputDto input,
        Stream receiptContent, string receiptFileName, string receiptContentType, long receiptFileSizeBytes, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<Dictionary<Guid, RefundDto>> LoadForPaymentsAsync(AdvertisementKind kind, IReadOnlyCollection<Guid> paymentIds, CancellationToken ct = default) =>
        Task.FromResult(new Dictionary<Guid, RefundDto>());

    public Task<HashSet<Guid>> LoadRefundedAdIdsAsync(AdvertisementKind kind, IReadOnlyCollection<Guid> adIds, CancellationToken ct = default) =>
        Task.FromResult(new HashSet<Guid>());

    public Task<ServiceResult<RefundReceiptFileDto>> GetReceiptAsync(Guid officeId, Guid refundId, AdvertisementKind? kind, CancellationToken ct = default) =>
        throw new NotImplementedException();
}
