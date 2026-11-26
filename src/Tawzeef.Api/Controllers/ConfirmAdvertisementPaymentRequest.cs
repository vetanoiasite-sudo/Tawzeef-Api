using Microsoft.AspNetCore.Mvc;

namespace Tawzeef.Api.Controllers;

/// <summary>An ASP.NET Core model-binding shape (IFormFile), so it can't live in Application —
/// BACKEND_GUIDELINES.md §9: Application never touches IFormFile directly. The receipt photo is
/// required (2026-11-25 product decision) — a payment can't be confirmed without one. Amount/Currency
/// dropped (peppy-greeting-lighthouse.md's plan) — the office now picks a package instead of typing
/// a price, so JobAdvertisementPackageId is the only thing driving the payment besides the receipt.</summary>
public class ConfirmAdvertisementPaymentRequest
{
    public Guid JobAdvertisementPackageId { get; set; }
    public IFormFile File { get; set; } = null!;
}
