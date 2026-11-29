using Tawzeef.Application.Common;

namespace Tawzeef.Application.Features.OfficeUsers;

/// <summary>Self-service — an office staff member/admin's own personal profile (name, photo),
/// separate from OfficeUserService (an admin inviting/managing OTHER staff) and from the office's
/// own profile (OfficeService — name, logo, address). Confirmed 2026-11-29: every active office
/// member gets this regardless of role (PermissionChecker.UniversalOfficeMemberPermissions).</summary>
public interface IOfficeUserProfileService
{
    Task<ServiceResult<OfficeUserProfileDto>> GetMyProfileAsync(Guid userId, CancellationToken ct = default);
    Task<ServiceResult<OfficeUserProfileDto>> UpdateMyProfileAsync(Guid userId, UpdateOfficeUserProfileDto dto, CancellationToken ct = default);
    Task<ServiceResult<OfficeUserProfileDto>> UploadPhotoAsync(
        Guid userId, Stream content, string originalFileName, string contentType, long fileSizeBytes, CancellationToken ct = default);
    Task<ServiceResult<OfficeUserPhotoFileDto>> GetPhotoAsync(Guid userId, CancellationToken ct = default);
}
