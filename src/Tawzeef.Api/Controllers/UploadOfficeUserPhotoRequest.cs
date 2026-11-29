using Microsoft.AspNetCore.Mvc;

namespace Tawzeef.Api.Controllers;

/// <summary>Same reasoning as UploadJobSeekerPhotoRequest — an IFormFile shape, so it stays in
/// Api, not Application (BACKEND_GUIDELINES.md §9).</summary>
public class UploadOfficeUserPhotoRequest
{
    public IFormFile File { get; set; } = null!;
}
