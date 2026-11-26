using Tawzeef.Application.Common;

namespace Tawzeef.Application.Features.JobAdvertisementPackages;

/// <summary>peppy-greeting-lighthouse.md's plan — each office manages its own 3 (or more) job
/// advertisement pricing tiers. API_DOCUMENTATION.md's /api/office/job-advertisement-packages routes.</summary>
public interface IJobAdvertisementPackageService
{
    Task<ServiceResult<IReadOnlyList<JobAdvertisementPackageDto>>> ListForOfficeAsync(Guid officeId, CancellationToken ct = default);
    Task<ServiceResult<JobAdvertisementPackageDto>> CreateAsync(Guid officeId, Guid userId, CreateJobAdvertisementPackageDto dto, CancellationToken ct = default);
    Task<ServiceResult<JobAdvertisementPackageDto>> UpdateAsync(Guid officeId, Guid userId, Guid id, UpdateJobAdvertisementPackageDto dto, CancellationToken ct = default);
    Task<ServiceResult<JobAdvertisementPackageDto>> ActivateAsync(Guid officeId, Guid userId, Guid id, CancellationToken ct = default);
    Task<ServiceResult<JobAdvertisementPackageDto>> DeactivateAsync(Guid officeId, Guid userId, Guid id, CancellationToken ct = default);
}
