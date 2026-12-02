using Tawzeef.Application.Common;

namespace Tawzeef.Application.Features.JobSeekers;

public interface IJobSeekerLanguageService
{
    Task<ServiceResult<List<JobSeekerLanguageDto>>> GetMyLanguagesAsync(Guid userId, CancellationToken ct = default);
    Task<ServiceResult<JobSeekerLanguageDto>> CreateAsync(Guid userId, CreateJobSeekerLanguageDto dto, CancellationToken ct = default);
    Task<ServiceResult<JobSeekerLanguageDto>> UpdateAsync(Guid userId, Guid id, UpdateJobSeekerLanguageDto dto, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(Guid userId, Guid id, CancellationToken ct = default);
}
