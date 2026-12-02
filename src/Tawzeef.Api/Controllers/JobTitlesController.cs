using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Common;
using Tawzeef.Application.Features.JobTitles;

namespace Tawzeef.Api.Controllers;

/// <summary>Anonymous (same reasoning as GovernoratesController/CitiesController). Categories come
/// from the pre-existing GET api/jobs/categories (JobCategory) — this only serves the specific
/// titles under one, since the two taxonomies merged (JobTitleOption.cs's own doc comment).</summary>
[Route("api/job-titles")]
[AllowAnonymous]
public class JobTitlesController(IJobTitleService service) : ApiControllerBase
{
    [HttpGet("options")]
    public async Task<IActionResult> ListOptions([FromQuery] Guid? categoryId, CancellationToken ct)
        => Respond(await service.ListOptionsAsync(categoryId, ct));

    [HttpGet("resolve-category")]
    public async Task<IActionResult> ResolveCategory([FromQuery] string title, CancellationToken ct)
        => Respond(await service.ResolveCategoryAsync(title, ct));
}
