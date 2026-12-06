using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Authorization;
using Tawzeef.Api.Common;
using Tawzeef.Application.Features.JobAdvertisementPackages;
using Tawzeef.Domain.Contracts;

namespace Tawzeef.Api.Controllers;

/// <summary>peppy-greeting-lighthouse.md's plan — each office has exactly 3 fixed job advertisement
/// packages (2026-12-06, OfficeDefaultPackages): list + edit price/duration/CV limit only.</summary>
[Route("api/office/job-advertisement-packages")]
public class OfficeJobAdvertisementPackagesController(IJobAdvertisementPackageService service, ICurrentUser currentUser) : ApiControllerBase
{
    [HttpGet]
    [RequiresPermission("jobadvertisementpackages.manage")]
    public async Task<IActionResult> List(CancellationToken ct)
        => Respond(await service.ListForOfficeAsync(RequireOfficeId(), ct));

    [HttpPut("{id:guid}")]
    [RequiresPermission("jobadvertisementpackages.manage")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateJobAdvertisementPackageDto dto, CancellationToken ct)
        => Respond(await service.UpdateAsync(RequireOfficeId(), RequireUserId(), id, dto, ct));

    private Guid RequireUserId() => currentUser.Id ?? throw new UnauthorizedAccessException();
    private Guid RequireOfficeId() => currentUser.OfficeId ?? throw new UnauthorizedAccessException();
}
