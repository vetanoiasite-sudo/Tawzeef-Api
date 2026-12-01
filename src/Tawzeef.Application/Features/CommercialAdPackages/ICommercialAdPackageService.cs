using Tawzeef.Application.Common;

namespace Tawzeef.Application.Features.CommercialAdPackages;

public interface ICommercialAdPackageService
{
    Task<ServiceResult<IReadOnlyList<CommercialAdPackageDto>>> ListForOfficeAsync(Guid officeId, CancellationToken ct = default);
    Task<ServiceResult<CommercialAdPackageDto>> CreateAsync(Guid officeId, Guid userId, CreateCommercialAdPackageDto dto, CancellationToken ct = default);
    Task<ServiceResult<CommercialAdPackageDto>> UpdateAsync(Guid officeId, Guid userId, Guid id, UpdateCommercialAdPackageDto dto, CancellationToken ct = default);
    Task<ServiceResult<CommercialAdPackageDto>> ActivateAsync(Guid officeId, Guid userId, Guid id, CancellationToken ct = default);
    Task<ServiceResult<CommercialAdPackageDto>> DeactivateAsync(Guid officeId, Guid userId, Guid id, CancellationToken ct = default);
}
