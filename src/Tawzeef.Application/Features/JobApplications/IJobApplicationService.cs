using Tawzeef.Application.Common;
using Tawzeef.Domain.Common;

namespace Tawzeef.Application.Features.JobApplications;

/// <summary>Job Seeker self-service — API_DOCUMENTATION.md §3.8's /api/job-seekers/me/applications routes.</summary>
public interface IJobApplicationService
{
    Task<ServiceResult<JobApplicationIdDto>> CreateAsync(Guid userId, CreateJobApplicationDto dto, CancellationToken ct = default, Guid? appliedByUserId = null);
    Task<ServiceResult<PagedResult<MyApplicationListItemDto>>> ListMineAsync(Guid userId, JobApplicationQueryDto query, CancellationToken ct = default);

    /// <summary>Confirmed 2026-12-02 (real complaint): the job seeker had no way to open one of
    /// their own applications and see its full status — the list page's own row only ever showed
    /// a one-line status tag. Same MyApplicationListItemDto shape as ListMineAsync, just for one
    /// application instead of a page of them.</summary>
    Task<ServiceResult<MyApplicationListItemDto>> GetMineByIdAsync(Guid userId, Guid id, CancellationToken ct = default);

    Task<ServiceResult> WithdrawAsync(Guid userId, Guid id, CancellationToken ct = default);
}
