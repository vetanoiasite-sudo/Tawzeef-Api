namespace Tawzeef.Domain.Enums;

/// <summary>
/// RBAC_PERMISSIONS.md §1: OfficeAdmin has the full permission set within its own office;
/// OfficeStaff gets a data-driven subset via <see cref="Tawzeef.Domain.Entities.Offices.StaffPermissionGrant"/>.
///
/// Viewer/FinanceAccounts/RecruitmentOfficer added 2026-11-26 (the office's real job titles —
/// مشاهد/حسابات مالية/مسؤول توظيف) — confirmed as a two-step rollout: for now every one of them
/// holds the full permission set too, exactly like OfficeAdmin (see
/// <see cref="OfficeRoleExtensions.IsFullAccess"/>, the one place this "temporarily full access"
/// decision lives). A later pass narrows each to its own real subset once the office tells us who
/// does what — when that happens, update IsFullAccess (and give these roles their own
/// StaffPermissionGrant-driven path like OfficeStaff), not this doc comment.
/// </summary>
public enum OfficeRole : byte
{
    OfficeAdmin = 0,
    OfficeStaff = 1,
    Viewer = 2,
    FinanceAccounts = 3,
    RecruitmentOfficer = 4,
}

public static class OfficeRoleExtensions
{
    /// <summary>The single place deciding which roles currently hold every permission
    /// automatically (OfficeAdmin always has; Viewer/FinanceAccounts/RecruitmentOfficer
    /// temporarily do too, per this enum's own doc comment) — never duplicate this check inline.</summary>
    public static bool IsFullAccess(this OfficeRole role) =>
        role is OfficeRole.OfficeAdmin or OfficeRole.Viewer or OfficeRole.FinanceAccounts or OfficeRole.RecruitmentOfficer;
}
