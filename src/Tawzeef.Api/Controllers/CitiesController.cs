using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Common;
using Tawzeef.Application.Features.Cities;

namespace Tawzeef.Api.Controllers;

/// <summary>Anonymous (same reasoning as GovernoratesController) — a cascading governorate->city
/// picker anywhere in the app reads from here instead of a frontend-hardcoded list.</summary>
[Route("api/[controller]")]
[AllowAnonymous]
public class CitiesController(ICityService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] Guid? governorateId, CancellationToken ct)
        => Respond(await service.ListAsync(governorateId, ct));
}
