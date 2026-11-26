using Tawzeef.Application.Features.JobAdvertisementPackages;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.JobAdvertisementPackages;

/// <summary>BUSINESS_REQUIREMENTS.md §21's tenant isolation rule applied to the new per-office
/// package catalogue — peppy-greeting-lighthouse.md's plan confirmed packages are per-office, not
/// a single platform-wide catalogue.</summary>
public class JobAdvertisementPackageServiceTests
{
    [Fact]
    public async Task ListForOfficeAsync_OnlyReturnsThatOfficesOwnPackagesOrderedByLevel()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var otherOfficeId = Guid.NewGuid();

        await uow.Repository<JobAdvertisementPackage>().AddRangeAsync(
        [
            new() { Id = Guid.NewGuid(), OfficeId = officeId, Name = "مميزة", Level = 3, Price = 350, Currency = "EGP", DurationDays = 30 },
            new() { Id = Guid.NewGuid(), OfficeId = officeId, Name = "أساسية", Level = 1, Price = 100, Currency = "EGP", CvViewLimit = 15, DurationDays = 15 },
            new() { Id = Guid.NewGuid(), OfficeId = otherOfficeId, Name = "Other office's", Level = 1, Price = 999, Currency = "EGP", DurationDays = 1 },
        ]);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementPackageService(uow);
        var result = await service.ListForOfficeAsync(officeId);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Data!.Count);
        Assert.Equal("أساسية", result.Data[0].Name); // Level 1 before Level 3
    }

    [Fact]
    public async Task UpdateAsync_PackageBelongsToAnotherOffice_ReturnsNotFound()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var otherOfficeId = Guid.NewGuid();
        var package = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = otherOfficeId, Name = "أساسية", Level = 1,
            Price = 100, Currency = "EGP", CvViewLimit = 15, DurationDays = 15,
        };
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementPackageService(uow);
        var result = await service.UpdateAsync(officeId, Guid.NewGuid(), package.Id, new UpdateJobAdvertisementPackageDto
        {
            Name = "تعديل", Level = 1, Price = 150, Currency = "EGP", CvViewLimit = 20, DurationDays = 15,
        });

        Assert.False(result.IsSuccess);
        Assert.Equal(Application.Common.ResultError.NotFound, result.Error);
    }

    [Fact]
    public async Task DeactivateAsync_ThenActivateAsync_TogglesIsActive()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var package = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = officeId, Name = "أساسية", Level = 1,
            Price = 100, Currency = "EGP", CvViewLimit = 15, DurationDays = 15,
        };
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementPackageService(uow);
        var userId = Guid.NewGuid();

        var deactivated = await service.DeactivateAsync(officeId, userId, package.Id);
        Assert.True(deactivated.IsSuccess);
        Assert.False(deactivated.Data!.IsActive);

        var activated = await service.ActivateAsync(officeId, userId, package.Id);
        Assert.True(activated.IsSuccess);
        Assert.True(activated.Data!.IsActive);
    }
}
