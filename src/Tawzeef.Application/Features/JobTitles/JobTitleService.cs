using Tawzeef.Application.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.Platform;

namespace Tawzeef.Application.Features.JobTitles;

public class JobTitleService(IUnitOfWork uow) : IJobTitleService
{
    public async Task<ServiceResult<List<JobTitleCategoryDto>>> ListCategoriesAsync(CancellationToken ct = default)
    {
        var categories = await uow.Repository<JobTitleCategory>().ListAsync(c => c.IsActive, ct: ct);
        return ServiceResult<List<JobTitleCategoryDto>>.Success(categories
            .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
            .Select(c => new JobTitleCategoryDto { Id = c.Id, Name = c.Name, DisplayOrder = c.DisplayOrder })
            .ToList());
    }

    public async Task<ServiceResult<List<JobTitleOptionDto>>> ListOptionsAsync(Guid? categoryId, CancellationToken ct = default)
    {
        var options = await uow.Repository<JobTitleOption>().ListAsync(
            o => o.IsActive && (categoryId == null || o.CategoryId == categoryId), ct: ct);
        return ServiceResult<List<JobTitleOptionDto>>.Success(options
            .OrderBy(o => o.DisplayOrder).ThenBy(o => o.Name)
            .Select(o => new JobTitleOptionDto { Id = o.Id, CategoryId = o.CategoryId, Name = o.Name, DisplayOrder = o.DisplayOrder })
            .ToList());
    }
}
