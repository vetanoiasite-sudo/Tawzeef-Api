using Tawzeef.Application.Common;

namespace Tawzeef.Application.Features.CommercialAdPackages;

public interface ICommercialAdPackageService
{
    Task<ServiceResult<IReadOnlyList<CommercialAdPackageDto>>> ListForOfficeAsync(Guid officeId, CancellationToken ct = default);
    Task<ServiceResult<CommercialAdPackageDto>> UpdateAsync(Guid officeId, Guid userId, Guid id, UpdateCommercialAdPackageDto dto, CancellationToken ct = default);
}
