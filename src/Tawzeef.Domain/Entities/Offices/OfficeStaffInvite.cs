using Tawzeef.Domain.Common;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Entities.Offices;

/// <summary>BUSINESS_REQUIREMENTS.md §12.3: SuperAdmin invites the first OfficeAdmin; an
/// OfficeAdmin invites the rest. The invitee sets their own password on accept
/// (AuthService.AcceptStaffInviteAsync) and the real ApplicationUser/UserOfficeMembership rows are
/// created then, never here. Nobody but the invitee ever sets or sees their password.
/// <para>Confirmed 2026-11-29, revised same day: the invite is identified by
/// <see cref="InviteToken"/>, emailed to the invitee as a one-time accept link
/// (OfficeUserService.InviteAsync) — not by mobile number. No phone number is collected anywhere
/// in this flow; Email doubles as both the notification target and the account's own login
/// username (AuthService.AcceptStaffInviteAsync sets ApplicationUser.UserName = Email,
/// PhoneNumber stays null — login was already by email for every account type).</para></summary>
public class OfficeStaffInvite : IEntity
{
    public Guid Id { get; set; }

    public Guid OfficeId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public OfficeRole Role { get; set; }

    /// <summary>A long random, URL-safe secret — the only thing that identifies this invite from
    /// the accept-invite link. Never guessable, never reused.</summary>
    public string InviteToken { get; set; } = string.Empty;

    /// <summary>One-time link, so it doesn't stay valid forever — 7 days from creation
    /// (OfficeUserService.InviteAsync).</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>Comma-separated PermissionCatalogue codes — only meaningful for OfficeStaff;
    /// empty for OfficeAdmin, who holds every permission automatically.</summary>
    public string PermissionCodesCsv { get; set; } = string.Empty;

    /// <summary>Comma-separated OfficeRoleTemplates codes (2026-12-08) — the role templates the
    /// invitee gets on accept; PermissionCodesCsv holds only the individual extras.</summary>
    public string TemplateCodesCsv { get; set; } = string.Empty;

    public Guid InvitedBy { get; set; }
    public DateTime? AcceptedAt { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
