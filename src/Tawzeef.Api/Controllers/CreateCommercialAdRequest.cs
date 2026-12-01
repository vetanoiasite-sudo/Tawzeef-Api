using Microsoft.AspNetCore.Mvc;

namespace Tawzeef.Api.Controllers;

/// <summary>An ASP.NET Core model-binding shape (IFormFile), so it can't live in Application —
/// BACKEND_GUIDELINES.md §9. The ad creative is required at creation time, unlike a job
/// advertisement which starts as plain text.</summary>
public class CreateCommercialAdRequest
{
    public Guid OfficeId { get; set; }
    public Guid CommercialAdPackageId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ClickThroughUrl { get; set; }
    public IFormFile Image { get; set; } = null!;
}
