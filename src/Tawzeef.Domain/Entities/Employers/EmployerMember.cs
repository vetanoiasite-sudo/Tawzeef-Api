using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.Employers;

public enum EmployerMemberStatus : byte
{
    Active = 0,
    Revoked = 1,
}

/// <summary>A company staff account (confirmed 2026-12-08): invited by the employer (owner =
/// Employer.UserId), works for the company — ads, applicants, interviews, follow-ups, complaints —
/// but never sees the company's sensitive data/documents and never manages staff. At most
/// EmployerAccounts.MaxStaff active per company; one company per account (unique UserId).</summary>
public class EmployerMember : IEntity
{
    public Guid Id { get; set; }
    public Guid EmployerId { get; set; }
    public Guid UserId { get; set; }
    public EmployerMemberStatus Status { get; set; } = EmployerMemberStatus.Active;
    public Guid InvitedBy { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
