using Tawzeef.Application.Common;

namespace Tawzeef.Application.Features.JobSeekers;

public interface IJobSeekerExperienceService
{
    Task<ServiceResult<List<JobSeekerExperienceDto>>> GetMyExperiencesAsync(Guid userId, CancellationToken ct = default);
    Task<ServiceResult<JobSeekerExperienceDto>> CreateAsync(Guid userId, CreateJobSeekerExperienceDto dto, CancellationToken ct = default);
    Task<ServiceResult<JobSeekerExperienceDto>> UpdateAsync(Guid userId, Guid id, UpdateJobSeekerExperienceDto dto, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(Guid userId, Guid id, CancellationToken ct = default);
}
