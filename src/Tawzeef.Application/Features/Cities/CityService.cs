using Tawzeef.Application.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.Platform;

namespace Tawzeef.Application.Features.Cities;

public class CityService(IUnitOfWork uow) : ICityService
{
    public async Task<ServiceResult<List<CityDto>>> ListAsync(Guid? governorateId, CancellationToken ct = default)
    {
        var cities = await uow.Repository<City>().ListAsync(
            c => c.IsActive && (governorateId == null || c.GovernorateId == governorateId), ct: ct);
        return ServiceResult<List<CityDto>>.Success(cities
            .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
            .Select(c => new CityDto { Id = c.Id, GovernorateId = c.GovernorateId, Name = c.Name, DisplayOrder = c.DisplayOrder })
            .ToList());
    }
}
