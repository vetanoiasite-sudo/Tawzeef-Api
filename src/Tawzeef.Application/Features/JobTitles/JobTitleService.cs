using Tawzeef.Application.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.Platform;

namespace Tawzeef.Application.Features.JobTitles;

// Confirmed 2026-12-02: categories are listed via the pre-existing GET api/jobs/categories
// (JobCategory) — see JobTitleOption.cs's own doc comment for why this merged.
public class JobTitleService(IUnitOfWork uow) : IJobTitleService
{
    public async Task<ServiceResult<List<JobTitleOptionDto>>> ListOptionsAsync(Guid? categoryId, CancellationToken ct = default)
    {
        var options = await uow.Repository<JobTitleOption>().ListAsync(
            o => o.IsActive && (categoryId == null || o.CategoryId == categoryId), ct: ct);
        return ServiceResult<List<JobTitleOptionDto>>.Success(options
            .OrderBy(o => o.DisplayOrder).ThenBy(o => o.Name)
            .Select(o => new JobTitleOptionDto { Id = o.Id, CategoryId = o.CategoryId, Name = o.Name, DisplayOrder = o.DisplayOrder })
            .ToList());
    }

    public async Task<ServiceResult<Guid?>> ResolveCategoryAsync(string title, CancellationToken ct = default)
    {
        var trimmed = title.Trim();
        var match = await uow.Repository<JobTitleOption>().FindAsync(o => o.IsActive && o.Name == trimmed, ct: ct);
        return ServiceResult<Guid?>.Success(match?.CategoryId);
    }
}
