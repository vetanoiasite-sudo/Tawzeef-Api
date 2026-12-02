using Tawzeef.Application.Common;

namespace Tawzeef.Application.Features.JobTitles;

public interface IJobTitleService
{
    Task<ServiceResult<List<JobTitleOptionDto>>> ListOptionsAsync(Guid? categoryId, CancellationToken ct = default);
}
