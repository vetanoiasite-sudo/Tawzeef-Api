using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Common;
using Tawzeef.Application.Features.JobTitles;

namespace Tawzeef.Api.Controllers;

/// <summary>Anonymous (same reasoning as GovernoratesController/CitiesController) — a cascading
/// job-title category/option picker anywhere in the app reads from here instead of a
/// frontend-hardcoded list.</summary>
[Route("api/job-titles")]
[AllowAnonymous]
public class JobTitlesController(IJobTitleService service) : ApiControllerBase
{
    [HttpGet("categories")]
    public async Task<IActionResult> ListCategories(CancellationToken ct)
        => Respond(await service.ListCategoriesAsync(ct));

    [HttpGet("options")]
    public async Task<IActionResult> ListOptions([FromQuery] Guid? categoryId, CancellationToken ct)
        => Respond(await service.ListOptionsAsync(categoryId, ct));
}
