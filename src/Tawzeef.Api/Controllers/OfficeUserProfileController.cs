using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Authorization;
using Tawzeef.Api.Common;
using Tawzeef.Application.Features.OfficeUsers;
using Tawzeef.Domain.Contracts;

namespace Tawzeef.Api.Controllers;

/// <summary>Self-service — an office staff member/admin's own personal profile (name, photo), not
/// the office review surface (OfficeUserService manages OTHER staff; OfficeService manages the
/// office's own profile). Confirmed 2026-11-29: every active office member gets this regardless of
/// role, via officeuserprofile.view/.edit (PermissionChecker.UniversalOfficeMemberPermissions).</summary>
[Route("api/office-users/me")]
public class OfficeUserProfileController(IOfficeUserProfileService service, ICurrentUser currentUser) : ApiControllerBase
{
    [HttpGet]
    [RequiresPermission("officeuserprofile.view")]
    public async Task<IActionResult> GetMyProfile(CancellationToken ct)
        => Respond(await service.GetMyProfileAsync(RequireUserId(), ct));

    [HttpPut]
    [RequiresPermission("officeuserprofile.edit")]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateOfficeUserProfileDto dto, CancellationToken ct)
        => Respond(await service.UpdateMyProfileAsync(RequireUserId(), dto, ct));

    [HttpPost("photo")]
    [RequiresPermission("officeuserprofile.edit")]
    public async Task<IActionResult> UploadPhoto([FromForm] UploadOfficeUserPhotoRequest request, CancellationToken ct)
    {
        if (request.File is null || request.File.Length == 0)
            return BadRequest(new { message = "الملف مطلوب." });

        await using var stream = request.File.OpenReadStream();
        return Respond(await service.UploadPhotoAsync(
            RequireUserId(), stream, request.File.FileName, request.File.ContentType, request.File.Length, ct));
    }

    /// <summary>Same "ordinary authenticated GET, no signed URL" pattern as every other private
    /// photo in this app (JobSeekersController.GetPhoto).</summary>
    [HttpGet("photo")]
    [RequiresPermission("officeuserprofile.view")]
    public async Task<IActionResult> GetPhoto(CancellationToken ct)
    {
        var result = await service.GetPhotoAsync(RequireUserId(), ct);
        if (!result.IsSuccess) return Respond(result);

        var file = result.Data!;
        return File(file.Content, string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType, file.FileName);
    }

    private Guid RequireUserId() => currentUser.Id ?? throw new UnauthorizedAccessException();
}
