using Tawzeef.Application.Common;

namespace Tawzeef.Application.Features.OfficeUsers;

public interface IOfficeUserService
{
    Task<ServiceResult> InviteAsync(
        Guid inviterId, bool inviterIsSuperAdmin, Guid? inviterOfficeId, InviteOfficeStaffDto dto, CancellationToken ct = default,
        string? requestOrigin = null);

    Task<ServiceResult<IReadOnlyList<OfficeUserDto>>> ListAsync(Guid officeId, Guid actingUserId, CancellationToken ct = default);

    Task<ServiceResult<OfficeUserDto>> UpdatePermissionsAsync(
        Guid officeId, Guid actingUserId, Guid membershipId, UpdateOfficeUserPermissionsDto dto, CancellationToken ct = default);

    Task<ServiceResult> DeactivateAsync(Guid officeId, Guid actingUserId, Guid membershipId, CancellationToken ct = default);

    /// <summary>The role templates and grantable permissions with their Arabic labels.</summary>
    OfficePermissionCatalogueDto GetCatalogue();

    /// <summary>"صلاحياتي" — the caller's own role, templates, duties and permissions.</summary>
    Task<ServiceResult<MyOfficePermissionsDto>> GetMyPermissionsAsync(Guid officeId, Guid userId, CancellationToken ct = default);
}
