using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Authorization;
using Tawzeef.Api.Common;
using Tawzeef.Application.Features.CommercialAdPackages;
using Tawzeef.Domain.Contracts;

namespace Tawzeef.Api.Controllers;

/// <summary>peppy-greeting-lighthouse.md's plan — each office has exactly 3 fixed commercial-ad
/// packages (2026-12-06, OfficeDefaultPackages): list + edit price/duration only.</summary>
[Route("api/office/commercial-ad-packages")]
public class OfficeCommercialAdPackagesController(ICommercialAdPackageService service, ICurrentUser currentUser) : ApiControllerBase
{
    [HttpGet]
    [RequiresPermission("commercialadpackages.manage")]
    public async Task<IActionResult> List(CancellationToken ct)
        => Respond(await service.ListForOfficeAsync(RequireOfficeId(), ct));

    [HttpPut("{id:guid}")]
    [RequiresPermission("commercialadpackages.manage")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCommercialAdPackageDto dto, CancellationToken ct)
        => Respond(await service.UpdateAsync(RequireOfficeId(), RequireUserId(), id, dto, ct));

    private Guid RequireUserId() => currentUser.Id ?? throw new UnauthorizedAccessException();
    private Guid RequireOfficeId() => currentUser.OfficeId ?? throw new UnauthorizedAccessException();
}
