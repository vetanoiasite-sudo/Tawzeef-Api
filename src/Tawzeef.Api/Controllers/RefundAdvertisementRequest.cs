using Tawzeef.Application.Features.Refunds;

namespace Tawzeef.Api.Controllers;

/// <summary>Multipart form for a refund (2026-12-08): the transfer image plus how much to give back
/// — all of it, an amount, or a percentage. IFormFile stays in the Api layer, same as
/// ConfirmAdvertisementPaymentRequest.</summary>
public class RefundAdvertisementRequest
{
    public IFormFile? File { get; set; }
    public RefundMode Mode { get; set; }
    public decimal? Value { get; set; }
}
