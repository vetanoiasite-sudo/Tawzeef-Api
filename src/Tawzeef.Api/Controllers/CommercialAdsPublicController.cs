using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Common;
using Tawzeef.Application.Features.CommercialAds;
using Tawzeef.Domain.Common;

namespace Tawzeef.Api.Controllers;

/// <summary>Anonymous — every Published, not-yet-expired commercial ad for one of the 3
/// placements, mirrors BannersController. peppy-greeting-lighthouse.md's plan §4.</summary>
[Route("api/commercial-ads")]
[AllowAnonymous]
public class CommercialAdsPublicController(ICommercialAdService service) : ApiControllerBase
{
    [HttpGet("public")]
    public async Task<IActionResult> List([FromQuery] CommercialAdPlacement placement, CancellationToken ct)
        => Respond(await service.ListPublicAsync(placement, ct));

    [HttpGet("{id:guid}/image")]
    public async Task<IActionResult> GetImage(Guid id, CancellationToken ct)
    {
        var image = await service.GetImageFileAsync(id, ct);
        if (image is null) return NotFound();

        return File(image.Content, image.ContentType);
    }
}
