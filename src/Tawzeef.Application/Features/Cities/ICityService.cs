using Tawzeef.Application.Common;

namespace Tawzeef.Application.Features.Cities;

/// <summary>Anonymous, read-only — same reasoning as IGovernorateService. A city/markaz always
/// belongs to exactly one governorate, so callers filter by GovernorateId (null returns every
/// city, rarely useful outside a cascading governorate->city picker). Reference data only: nothing
/// in the app lets anyone add/edit a row.</summary>
public interface ICityService
{
    Task<ServiceResult<List<CityDto>>> ListAsync(Guid? governorateId, CancellationToken ct = default);
}
