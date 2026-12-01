using Tawzeef.Application.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.CommercialAds;

namespace Tawzeef.Application.Features.CommercialAdPackages;

public class CommercialAdPackageService(IUnitOfWork uow) : ICommercialAdPackageService
{
    public async Task<ServiceResult<IReadOnlyList<CommercialAdPackageDto>>> ListForOfficeAsync(Guid officeId, CancellationToken ct = default)
    {
        var packages = await uow.Repository<CommercialAdPackage>().ListAsync(p => p.OfficeId == officeId, ct: ct);
        return ServiceResult<IReadOnlyList<CommercialAdPackageDto>>.Success(
            packages.OrderBy(p => p.Level).Select(p => p.ToDto()).ToList());
    }

    public async Task<ServiceResult<CommercialAdPackageDto>> CreateAsync(
        Guid officeId, Guid userId, CreateCommercialAdPackageDto dto, CancellationToken ct = default)
    {
        var package = dto.ToEntity(officeId);
        package.CreatedBy = userId;

        await uow.Repository<CommercialAdPackage>().AddAsync(package, ct);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<CommercialAdPackageDto>.Success(package.ToDto());
    }

    public async Task<ServiceResult<CommercialAdPackageDto>> UpdateAsync(
        Guid officeId, Guid userId, Guid id, UpdateCommercialAdPackageDto dto, CancellationToken ct = default)
    {
        var package = await FindOwnPackageAsync(officeId, id, ct);
        if (package is null) return ServiceResult<CommercialAdPackageDto>.NotFound("الباقة غير موجودة.");

        package.ApplyUpdate(dto);
        package.ModifiedBy = userId;
        package.ModifiedDate = DateTime.UtcNow;
        uow.Repository<CommercialAdPackage>().Update(package);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<CommercialAdPackageDto>.Success(package.ToDto());
    }

    public Task<ServiceResult<CommercialAdPackageDto>> ActivateAsync(Guid officeId, Guid userId, Guid id, CancellationToken ct = default) =>
        SetActiveAsync(officeId, userId, id, true, ct);

    public Task<ServiceResult<CommercialAdPackageDto>> DeactivateAsync(Guid officeId, Guid userId, Guid id, CancellationToken ct = default) =>
        SetActiveAsync(officeId, userId, id, false, ct);

    private async Task<ServiceResult<CommercialAdPackageDto>> SetActiveAsync(
        Guid officeId, Guid userId, Guid id, bool isActive, CancellationToken ct)
    {
        var package = await FindOwnPackageAsync(officeId, id, ct);
        if (package is null) return ServiceResult<CommercialAdPackageDto>.NotFound("الباقة غير موجودة.");

        package.IsActive = isActive;
        package.ModifiedBy = userId;
        package.ModifiedDate = DateTime.UtcNow;
        uow.Repository<CommercialAdPackage>().Update(package);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<CommercialAdPackageDto>.Success(package.ToDto());
    }

    private Task<CommercialAdPackage?> FindOwnPackageAsync(Guid officeId, Guid id, CancellationToken ct) =>
        uow.Repository<CommercialAdPackage>().FindAsync(p => p.Id == id && p.OfficeId == officeId, ct: ct);
}
