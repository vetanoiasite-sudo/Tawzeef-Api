using Microsoft.AspNetCore.Mvc;

namespace Tawzeef.Api.Controllers;

/// <summary>An ASP.NET Core model-binding shape (IFormFile), so it can't live in Application —
/// BACKEND_GUIDELINES.md §9: Application never touches IFormFile directly. The receipt photo is
/// required (2026-11-25 product decision) — a payment can't be confirmed without one. No package
/// field (confirmed 2026-11-30): the employer already picked the package at ad-creation time, so
/// this request carries only the receipt.</summary>
public class ConfirmAdvertisementPaymentRequest
{
    public IFormFile File { get; set; } = null!;
}
