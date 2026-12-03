using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobSeekers;

namespace Tawzeef.Application.Features.Complaints;

/// <summary>Confirmed 2026-12-03 (BUSINESS_REQUIREMENTS §11.1/§11.2): the office must see WHO sent
/// a complaint or suggestion — it only ever saw the sender type. Resolves each sender's user id to
/// their job-seeker full name or company display name. Office-facing only; the complaint's subject
/// never sees this.</summary>
internal static class SenderNameResolver
{
    public static async Task<Dictionary<Guid, string>> ResolveAsync(IUnitOfWork uow, IEnumerable<Guid> userIds, CancellationToken ct)
    {
        var ids = userIds.Distinct().ToList();
        var names = new Dictionary<Guid, string>();
        if (ids.Count == 0) return names;

        foreach (var p in await uow.Repository<JobSeekerProfile>().ListAsync(p => ids.Contains(p.UserId), ct: ct))
            names[p.UserId] = p.FullName;
        foreach (var e in await uow.Repository<Employer>().ListAsync(e => ids.Contains(e.UserId), ct: ct))
            names.TryAdd(e.UserId, e.DisplayName);
        return names;
    }
}
