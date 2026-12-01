using Tawzeef.Application.Common;
using Tawzeef.Domain.Common;

namespace Tawzeef.Application.Features.PublicJobs;

/// <summary>Anonymous, no-login public job board — API_DOCUMENTATION.md §3.7.</summary>
public interface IPublicJobSearchService
{
    /// <summary>Works with no caller at all (true anonymous browsing). When <paramref name="requestingUserId"/>
    /// resolves to an active JobSeekerProfile, results are re-ranked — same listing, same filters,
    /// just jobs that match the seeker's own job title/category float to the top (confirmed
    /// 2026-11-26: reuse JobTitleSynonyms + the existing DesiredCategoryId/CategoryId pairing
    /// instead of building a new matching system).</summary>
    Task<ServiceResult<PagedResult<JobListItemDto>>> SearchAsync(JobSearchQueryDto query, Guid? requestingUserId = null, CancellationToken ct = default);
    /// <summary>When <paramref name="requestingUserId"/> resolves to a JobSeekerProfile, the
    /// returned DTO's MyApplicationId is set to that seeker's own active application for this ad,
    /// if any (JobDetailsDto's own doc comment).</summary>
    Task<ServiceResult<JobDetailsDto>> GetByIdAsync(Guid id, Guid? requestingUserId = null, CancellationToken ct = default);
    Task<ServiceResult<PublicPlatformStatsDto>> GetPlatformStatsAsync(CancellationToken ct = default);
    Task<ServiceResult<List<CityCountDto>>> GetCitiesAsync(CancellationToken ct = default);
}
