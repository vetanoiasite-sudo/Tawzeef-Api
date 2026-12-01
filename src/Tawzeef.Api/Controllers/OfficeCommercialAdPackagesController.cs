using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Authorization;
using Tawzeef.Api.Common;
using Tawzeef.Application.Features.CommercialAdPackages;
using Tawzeef.Domain.Contracts;

namespace Tawzeef.Api.Controllers;

/// <summary>peppy-greeting-lighthouse.md's plan — each office manages its own commercial-ad
/// pricing tiers here, mirroring OfficeJobAdvertisementPackagesController exactly.</summary>
[Route("api/office/commercial-ad-packages")]
public class OfficeCommercialAdPackagesController(ICommercialAdPackageService service, ICurrentUser currentUser) : ApiControllerBase
{
    [HttpGet]
    [RequiresPermission("commercialadpackages.manage")]
    public async Task<IActionResult> List(CancellationToken ct)
        => Respond(await service.ListForOfficeAsync(RequireOfficeId(), ct));

    [HttpPost]
    [RequiresPermission("commercialadpackages.manage")]
    public async Task<IActionResult> Create([FromBody] CreateCommercialAdPackageDto dto, CancellationToken ct)
        => Respond(await service.CreateAsync(RequireOfficeId(), RequireUserId(), dto, ct));

    [HttpPut("{id:guid}")]
    [RequiresPermission("commercialadpackages.manage")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCommercialAdPackageDto dto, CancellationToken ct)
        => Respond(await service.UpdateAsync(RequireOfficeId(), RequireUserId(), id, dto, ct));

    [HttpPost("{id:guid}/activate")]
    [RequiresPermission("commercialadpackages.manage")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
        => Respond(await service.ActivateAsync(RequireOfficeId(), RequireUserId(), id, ct));

    [HttpPost("{id:guid}/deactivate")]
    [RequiresPermission("commercialadpackages.manage")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
        => Respond(await service.DeactivateAsync(RequireOfficeId(), RequireUserId(), id, ct));

    private Guid RequireUserId() => currentUser.Id ?? throw new UnauthorizedAccessException();
    private Guid RequireOfficeId() => currentUser.OfficeId ?? throw new UnauthorizedAccessException();
}
