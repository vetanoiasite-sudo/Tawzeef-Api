using Tawzeef.Application.Common;

namespace Tawzeef.Application.Features.JobAdvertisementPackages;

/// <summary>peppy-greeting-lighthouse.md's plan — each office has exactly 3 fixed job
/// advertisement packages (2026-12-06) — price/duration/CV limit editable only. API_DOCUMENTATION.md's /api/office/job-advertisement-packages routes.</summary>
public interface IJobAdvertisementPackageService
{
    Task<ServiceResult<IReadOnlyList<JobAdvertisementPackageDto>>> ListForOfficeAsync(Guid officeId, CancellationToken ct = default);
    Task<ServiceResult<JobAdvertisementPackageDto>> UpdateAsync(Guid officeId, Guid userId, Guid id, UpdateJobAdvertisementPackageDto dto, CancellationToken ct = default);
}
