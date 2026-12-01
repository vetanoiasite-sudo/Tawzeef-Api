using Microsoft.AspNetCore.Mvc;

namespace Tawzeef.Api.Controllers;

/// <summary>Confirmed 2026-11-30: no package field anymore — the advertiser already picked one at
/// creation, this is just the receipt upload.</summary>
public class ConfirmCommercialAdPaymentRequest
{
    public IFormFile File { get; set; } = null!;
}
