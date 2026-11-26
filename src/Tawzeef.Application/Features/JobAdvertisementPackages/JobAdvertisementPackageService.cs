using Tawzeef.Application.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.JobAdvertisements;

namespace Tawzeef.Application.Features.JobAdvertisementPackages;

public class JobAdvertisementPackageService(IUnitOfWork uow) : IJobAdvertisementPackageService
{
    public async Task<ServiceResult<IReadOnlyList<JobAdvertisementPackageDto>>> ListForOfficeAsync(Guid officeId, CancellationToken ct = default)
    {
        var packages = await uow.Repository<JobAdvertisementPackage>().ListAsync(p => p.OfficeId == officeId, ct: ct);
        return ServiceResult<IReadOnlyList<JobAdvertisementPackageDto>>.Success(
            packages.OrderBy(p => p.Level).Select(p => p.ToDto()).ToList());
    }

    public async Task<ServiceResult<JobAdvertisementPackageDto>> CreateAsync(
        Guid officeId, Guid userId, CreateJobAdvertisementPackageDto dto, CancellationToken ct = default)
    {
        var package = dto.ToEntity(officeId);
        package.CreatedBy = userId;

        await uow.Repository<JobAdvertisementPackage>().AddAsync(package, ct);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobAdvertisementPackageDto>.Success(package.ToDto());
    }

    public async Task<ServiceResult<JobAdvertisementPackageDto>> UpdateAsync(
        Guid officeId, Guid userId, Guid id, UpdateJobAdvertisementPackageDto dto, CancellationToken ct = default)
    {
        var package = await FindOwnPackageAsync(officeId, id, ct);
        if (package is null) return ServiceResult<JobAdvertisementPackageDto>.NotFound("الباقة غير موجودة.");

        package.ApplyUpdate(dto);
        package.ModifiedBy = userId;
        package.ModifiedDate = DateTime.UtcNow;
        uow.Repository<JobAdvertisementPackage>().Update(package);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobAdvertisementPackageDto>.Success(package.ToDto());
    }

    public Task<ServiceResult<JobAdvertisementPackageDto>> ActivateAsync(Guid officeId, Guid userId, Guid id, CancellationToken ct = default) =>
        SetActiveAsync(officeId, userId, id, true, ct);

    public Task<ServiceResult<JobAdvertisementPackageDto>> DeactivateAsync(Guid officeId, Guid userId, Guid id, CancellationToken ct = default) =>
        SetActiveAsync(officeId, userId, id, false, ct);

    private async Task<ServiceResult<JobAdvertisementPackageDto>> SetActiveAsync(
        Guid officeId, Guid userId, Guid id, bool isActive, CancellationToken ct)
    {
        var package = await FindOwnPackageAsync(officeId, id, ct);
        if (package is null) return ServiceResult<JobAdvertisementPackageDto>.NotFound("الباقة غير موجودة.");

        package.IsActive = isActive;
        package.ModifiedBy = userId;
        package.ModifiedDate = DateTime.UtcNow;
        uow.Repository<JobAdvertisementPackage>().Update(package);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobAdvertisementPackageDto>.Success(package.ToDto());
    }

    private Task<JobAdvertisementPackage?> FindOwnPackageAsync(Guid officeId, Guid id, CancellationToken ct) =>
        uow.Repository<JobAdvertisementPackage>().FindAsync(p => p.Id == id && p.OfficeId == officeId, ct: ct);
}
