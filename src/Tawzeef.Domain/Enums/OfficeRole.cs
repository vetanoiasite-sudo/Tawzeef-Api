namespace Tawzeef.Domain.Enums;

/// <summary>
/// OfficeAdmin (shown as "مدير الخدمة" since 2026-12-08) holds every permission within its own
/// office; OfficeStaff holds role templates (StaffRoleAssignment / OfficeRoleTemplates) plus
/// individual extras (StaffPermissionGrant).
///
/// Viewer/FinanceAccounts/RecruitmentOfficer (2026-11-26) were a temporary full-access stopgap;
/// confirmed 2026-12-08 they're replaced by templates — migration
/// OfficeRoleTemplatesRefundsDataEntry turned every such membership/invite into OfficeStaff + the
/// nearest template. The values stay only so old rows can still be read; nothing assigns them.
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
    /// <summary>The single place deciding which role holds every permission automatically —
    /// only مدير الخدمة (OfficeAdmin). Never duplicate this check inline.</summary>
    public static bool IsFullAccess(this OfficeRole role) => role is OfficeRole.OfficeAdmin;
}
