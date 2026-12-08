using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.Employers;

/// <summary>Same shape as OfficeStaffInvite: a one-time emailed link (7 days) where the invitee
/// sets their own password; the account and EmployerMember are created on accept.</summary>
public class EmployerStaffInvite : IEntity
{
    public Guid Id { get; set; }
    public Guid EmployerId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string InviteToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public Guid InvitedBy { get; set; }
    public DateTime? AcceptedAt { get; set; }

    /// <summary>Set when the owner withdraws a pending invite.</summary>
    public DateTime? CancelledAt { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
