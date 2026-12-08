using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.Employers;

namespace Tawzeef.Application.Common;

/// <summary>Which company a signed-in user works for (2026-12-08): the owner (Employer.UserId) or
/// an active staff member (EmployerMember). Every day-to-day employer action — ads, applicants,
/// interviews, follow-ups, complaints — resolves the company through here, so staff act for the
/// company exactly like the owner. Owner-only things (company profile, documents, staff) keep
/// looking up Employer.UserId directly.</summary>
public static class EmployerAccounts
{
    public const int MaxStaff = 5;

    public static async Task<Employer?> FindForUserAsync(IUnitOfWork uow, Guid userId, CancellationToken ct = default)
    {
        var owned = await uow.Repository<Employer>().FindAsync(e => e.UserId == userId, ct: ct);
        if (owned is not null) return owned;

        var member = await uow.Repository<EmployerMember>().FindAsync(
            m => m.UserId == userId && m.Status == EmployerMemberStatus.Active, ct: ct);
        return member is null ? null : await uow.Repository<Employer>().FindAsync(e => e.Id == member.EmployerId, ct: ct);
    }

    /// <summary>The company's account ids: owner + active staff.</summary>
    public static async Task<List<Guid>> AccountIdsAsync(IUnitOfWork uow, Employer employer, CancellationToken ct = default)
    {
        var staff = await uow.Repository<EmployerMember>().ListAsync(
            m => m.EmployerId == employer.Id && m.Status == EmployerMemberStatus.Active, ct: ct);
        return [employer.UserId, .. staff.Select(m => m.UserId)];
    }

    /// <summary>For "my complaints/suggestions": a company account sees everything the company sent
    /// (owner + every staff member, stopped ones included); anyone else just themselves.</summary>
    public static async Task<List<Guid>> SenderIdsForUserAsync(IUnitOfWork uow, Guid userId, CancellationToken ct = default)
    {
        var employer = await FindForUserAsync(uow, userId, ct);
        if (employer is null) return [userId];
        var members = await uow.Repository<EmployerMember>().ListAsync(m => m.EmployerId == employer.Id, ct: ct);
        return [employer.UserId, .. members.Select(m => m.UserId)];
    }

    /// <summary>Appends a "who did what" row (saved with the caller's own SaveChanges).</summary>
    public static Task LogAsync(IUnitOfWork uow, Guid employerId, Guid userId, string action, string? relatedType = null, Guid? relatedId = null, CancellationToken ct = default) =>
        uow.Repository<EmployerActivity>().AddAsync(new EmployerActivity
        {
            Id = Guid.NewGuid(), EmployerId = employerId, UserId = userId, Action = action, RelatedType = relatedType, RelatedId = relatedId,
        }, ct);
}
