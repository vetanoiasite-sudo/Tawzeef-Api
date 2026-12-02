using Tawzeef.Application.Common;

namespace Tawzeef.Application.Features.JobTitles;

public interface IJobTitleService
{
    Task<ServiceResult<List<JobTitleOptionDto>>> ListOptionsAsync(Guid? categoryId, CancellationToken ct = default);

    /// <summary>Finds the JobCategory a specific job title belongs to, for a profile saved before
    /// the category cascade existed (plain free text, no stored category) — lets the edit form
    /// re-link it automatically when the saved text happens to exactly match a seeded title,
    /// instead of always falling back to "pick it again" (JobTitleOption.cs's own doc comment).</summary>
    Task<ServiceResult<Guid?>> ResolveCategoryAsync(string title, CancellationToken ct = default);
}
