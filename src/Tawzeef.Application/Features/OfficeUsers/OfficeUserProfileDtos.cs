using System.ComponentModel.DataAnnotations;

namespace Tawzeef.Application.Features.OfficeUsers;

public class OfficeUserProfileDto
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? OfficeName { get; set; }

    /// <summary>Whether a personal photo is set — never a raw URL (private, not public like the
    /// office's own logo); the frontend fetches it through the authenticated
    /// GET /api/office-users/me/photo, same convention as JobSeekerProfileDto.HasPhoto.</summary>
    public bool HasPhoto { get; set; }

    /// <summary>Changes on every new upload — the frontend re-fetches the photo when it changes.</summary>
    public string? PhotoVersion { get; set; }
}

public class UpdateOfficeUserProfileDto
{
    [Required(ErrorMessage = "الاسم الكامل مطلوب."), MaxLength(200, ErrorMessage = "الاسم طويل أكتر من اللازم.")]
    public string FullName { get; set; } = string.Empty;
}

public class OfficeUserPhotoFileDto
{
    public Stream Content { get; set; } = Stream.Null;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
}
