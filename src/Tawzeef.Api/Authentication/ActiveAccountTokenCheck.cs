using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Tawzeef.Domain.Enums;
using Tawzeef.Domain.Identity;

namespace Tawzeef.Api.Authentication;

public enum AccountTokenOutcome
{
    Active,
    NotFound,
    Inactive,
}

/// <summary>
/// BACKEND_GUIDELINES.md §12: re-check the account on every request, not just at login — a token
/// minted before a deactivation is otherwise valid for its full lifetime. Kept in its own class so
/// it's unit-testable outside a host.
/// </summary>
public static class ActiveAccountTokenCheck
{
    /// <param name="isOfficeActive">Confirmed 2026-12-03 (product owner): a token carrying an
    /// office_id is rejected once that office is deactivated — its staff are locked out, including
    /// sessions opened before the deactivation.</param>
    public static async Task<AccountTokenOutcome> ValidateAsync(
        ClaimsPrincipal? principal, UserManager<ApplicationUser> users, Func<Guid, Task<bool>>? isOfficeActive = null)
    {
        var userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return AccountTokenOutcome.NotFound;

        var user = await users.FindByIdAsync(userId);
        if (user is null) return AccountTokenOutcome.NotFound;

        if (user.AccountStatus != AccountStatus.Active) return AccountTokenOutcome.Inactive;

        // Confirmed 2026-12-03: a token minted before a password reset carries the old stamp —
        // reject it. Tokens issued before this claim existed (no claim) stay valid until expiry.
        var tokenStamp = principal!.FindFirstValue(Tawzeef.Infrastructure.Authentication.JwtTokenGenerator.SecurityStampClaimType);
        if (tokenStamp is not null && tokenStamp != user.SecurityStamp) return AccountTokenOutcome.Inactive;

        if (isOfficeActive is not null && !user.IsSuperAdmin
            && Guid.TryParse(principal!.FindFirstValue("office_id"), out var officeId)
            && !await isOfficeActive(officeId))
            return AccountTokenOutcome.Inactive;

        return AccountTokenOutcome.Active;
    }
}
