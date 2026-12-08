using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Common;

/// <summary>The one rule for what an office member may do (2026-12-08): مدير الخدمة
/// (OfficeAdmin) holds every catalogued code; everyone else holds the union of their role
/// templates' codes, their individual extra grants, and the universal member codes — minus the
/// OfficeAdmin-only codes, which no template or grant can give. Used by PermissionChecker (what
/// the backend allows), AuthService (what the login response tells the frontend) and the
/// office-users screens, so the three can never drift apart.</summary>
public static class EffectivePermissions
{
    public static IReadOnlySet<string> Compute(OfficeRole role, IEnumerable<string> templateCodes, IEnumerable<string> grantCodes)
    {
        if (role.IsFullAccess())
            return PermissionCatalogue.All.Select(p => p.Code).ToHashSet();

        var codes = new HashSet<string>(PermissionCatalogue.UniversalOfficeMemberPermissions);
        foreach (var templateCode in templateCodes)
        {
            var template = OfficeRoleTemplates.Find(templateCode);
            if (template is not null) codes.UnionWith(template.PermissionCodes);
        }
        codes.UnionWith(grantCodes);
        codes.ExceptWith(PermissionCatalogue.OfficeAdminOnly);
        return codes;
    }
}
