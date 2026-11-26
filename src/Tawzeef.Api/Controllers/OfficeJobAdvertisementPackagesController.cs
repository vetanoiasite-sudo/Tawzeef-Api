using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Authorization;
using Tawzeef.Api.Common;
using Tawzeef.Application.Features.JobAdvertisementPackages;
using Tawzeef.Domain.Contracts;

namespace Tawzeef.Api.Controllers;

/// <summary>peppy-greeting-lighthouse.md's plan — each office manages its own job advertisement
/// pricing tiers here (seeded with 3 defaults on office creation, OfficeService.CreateAsync).</summary>
[Route("api/office/job-advertisement-packages")]
public class OfficeJobAdvertisementPackagesController(IJobAdvertisementPackageService service, ICurrentUser currentUser) : ApiControllerBase
{
    [HttpGet]
    [RequiresPermission("jobadvertisementpackages.manage")]
    public async Task<IActionResult> List(CancellationToken ct)
        => Respond(await service.ListForOfficeAsync(RequireOfficeId(), ct));

    [HttpPost]
    [RequiresPermission("jobadvertisementpackages.manage")]
    public async Task<IActionResult> Create([FromBody] CreateJobAdvertisementPackageDto dto, CancellationToken ct)
        => Respond(await service.CreateAsync(RequireOfficeId(), RequireUserId(), dto, ct));

    [HttpPut("{id:guid}")]
    [RequiresPermission("jobadvertisementpackages.manage")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateJobAdvertisementPackageDto dto, CancellationToken ct)
        => Respond(await service.UpdateAsync(RequireOfficeId(), RequireUserId(), id, dto, ct));

    [HttpPost("{id:guid}/activate")]
    [RequiresPermission("jobadvertisementpackages.manage")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
        => Respond(await service.ActivateAsync(RequireOfficeId(), RequireUserId(), id, ct));

    [HttpPost("{id:guid}/deactivate")]
    [RequiresPermission("jobadvertisementpackages.manage")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
        => Respond(await service.DeactivateAsync(RequireOfficeId(), RequireUserId(), id, ct));

    private Guid RequireUserId() => currentUser.Id ?? throw new UnauthorizedAccessException();
    private Guid RequireOfficeId() => currentUser.OfficeId ?? throw new UnauthorizedAccessException();
}
