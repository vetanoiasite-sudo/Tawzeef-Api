using System.ComponentModel.DataAnnotations;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.OfficeUsers;

/// <summary>API_DOCUMENTATION.md §3.3. OfficeId is only read for a SuperAdmin caller — an
/// OfficeAdmin always invites into their own office regardless of what's sent here.</summary>
public class InviteOfficeStaffDto
{
    [Required(ErrorMessage = "الاسم الكامل مطلوب."), MaxLength(200, ErrorMessage = "الاسم طويل أكتر من اللازم.")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>The invite's one and only identifier — OfficeUserService.InviteAsync emails a
    /// one-time accept link here. The invitee provides their own mobile number later, at accept
    /// time (AcceptOfficeInviteDto's doc comment).</summary>
    [Required(ErrorMessage = "البريد الإلكتروني مطلوب."), MaxLength(200, ErrorMessage = "البريد الإلكتروني طويل أكتر من اللازم."), EmailAddress(ErrorMessage = "البريد الإلكتروني ده غير صالح.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "لازم تحدد الدور.")]
    public OfficeRole Role { get; set; }

    /// <summary>Only meaningful when Role is OfficeStaff — an OfficeAdmin invite must leave this
    /// empty, since that role holds every permission automatically.</summary>
    public List<string> PermissionCodes { get; set; } = [];

    public Guid? OfficeId { get; set; }
}

public class UpdateOfficeUserPermissionsDto
{
    public List<string> PermissionCodes { get; set; } = [];
}

public class OfficeUserDto
{
    public Guid MembershipId { get; set; }
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string MembershipStatus { get; set; } = string.Empty;
    public List<string> PermissionCodes { get; set; } = [];
}
