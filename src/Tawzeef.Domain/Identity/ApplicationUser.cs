using Microsoft.AspNetCore.Identity;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Identity;

/// <summary>
/// RBAC_PERMISSIONS.md §0 item 10: login is by <see cref="IdentityUser{TKey}.PhoneNumber"/>,
/// confirmed via OTP (see <see cref="Tawzeef.Domain.Entities.Auth.OtpVerification"/>) before
/// <see cref="IdentityUser{TKey}.PhoneNumberConfirmed"/> is set.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;

    /// <summary>Platform-level flag, orthogonal to office membership. RBAC_PERMISSIONS.md §1.</summary>
    public bool IsSuperAdmin { get; set; }

    public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;

    /// <summary>Confirmed 2026-11-29: self-service personal profile for an office staff
    /// member/admin — a name/photo they manage themselves, separate from the office's own profile
    /// (EmploymentOffice.LogoStorageKey) and from any other account type's own photo field
    /// (JobSeekerProfile.PhotoStorageKey). Only meaningful for an account with an active
    /// UserOfficeMembership; null for every other account type.</summary>
    public string? PhotoStorageKey { get; set; }
    public string? PhotoOriginalFileName { get; set; }
    public string? PhotoContentType { get; set; }

    /// <summary>When this account agreed to the terms & conditions / privacy policy at
    /// registration — null only for accounts created before this requirement existed (office
    /// staff invites, SuperAdmin seed), since those flows never collect it.</summary>
    public DateTime? AcceptedTermsAt { get; set; }
}
