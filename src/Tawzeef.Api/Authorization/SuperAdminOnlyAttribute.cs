using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Tawzeef.Application.Common;
using Tawzeef.Domain.Contracts;

namespace Tawzeef.Api.Authorization;

/// <summary>Confirmed 2026-12-03 (full-project audit): the platform-wide office endpoints
/// (list/create/edit/activate/deactivate/stats/export/logo by id) were gated only by plain
/// offices.* codes, which every full-access office role (OfficeAdmin, Viewer, FinanceAccounts,
/// RecruitmentOfficer) holds for its OWN office — so office A's admin could deactivate or rename
/// office B. RBAC_PERMISSIONS.md: "offices — Super Admin only". This runs in addition to
/// [RequiresPermission] and refuses anyone who isn't SuperAdmin with a 403.</summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class SuperAdminOnlyAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var currentUser = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
        if (currentUser.IsSuperAdmin) return;

        context.Result = new ObjectResult(ServiceResult.Forbidden("الإجراء ده متاح لمدير المنصة بس."))
        {
            StatusCode = StatusCodes.Status403Forbidden,
        };
    }
}
