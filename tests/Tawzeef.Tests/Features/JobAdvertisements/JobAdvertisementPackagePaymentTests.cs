using Microsoft.Extensions.Configuration;
using Tawzeef.Application.Features.JobAdvertisements;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.JobAdvertisements;

/// <summary>peppy-greeting-lighthouse.md's plan: ConfirmPaymentAsync now derives everything from
/// the office's own chosen package instead of a free-typed amount.</summary>
public class JobAdvertisementPackagePaymentTests
{
    private static (Employer Employer, JobAdvertisement Ad) BuildAwaitingPaymentAd(Guid officeId)
    {
        var employer = new Employer
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            LegalName = "Acme",
            DisplayName = "Acme",
        };
        var ad = new JobAdvertisement
        {
            Id = Guid.NewGuid(),
            OfficeId = officeId,
            EmployerId = employer.Id,
            Title = "Chef",
            Status = JobAdvertisementStatus.ApprovedAwaitingPayment,
        };
        return (employer, ad);
    }

    [Fact]
    public async Task ConfirmPaymentAsync_PackageBelongsToAnotherOffice_ReturnsNotFound()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var otherOfficeId = Guid.NewGuid();
        var (employer, ad) = BuildAwaitingPaymentAd(officeId);
        var foreignPackage = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = otherOfficeId, Name = "Foreign", Level = 1,
            Price = 100, Currency = "EGP", CvViewLimit = 15, DurationDays = 15,
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(foreignPackage);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build());

        var result = await service.ConfirmPaymentAsync(
            officeId, Guid.NewGuid(), ad.Id,
            new ConfirmAdvertisementPaymentDto { JobAdvertisementPackageId = foreignPackage.Id },
            new MemoryStream([1]), "r.pdf", "application/pdf", 1);

        Assert.False(result.IsSuccess);
        Assert.Equal(Application.Common.ResultError.NotFound, result.Error);
    }

    [Fact]
    public async Task ConfirmPaymentAsync_PackageIsInactive_ReturnsInvalid()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var (employer, ad) = BuildAwaitingPaymentAd(officeId);
        var inactivePackage = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = officeId, Name = "Retired", Level = 1,
            Price = 100, Currency = "EGP", CvViewLimit = 15, DurationDays = 15, IsActive = false,
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(inactivePackage);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build());

        var result = await service.ConfirmPaymentAsync(
            officeId, Guid.NewGuid(), ad.Id,
            new ConfirmAdvertisementPaymentDto { JobAdvertisementPackageId = inactivePackage.Id },
            new MemoryStream([1]), "r.pdf", "application/pdf", 1);

        Assert.False(result.IsSuccess);
        Assert.Equal(Application.Common.ResultError.Validation, result.Error);
    }

    [Fact]
    public async Task ConfirmPaymentAsync_ValidPackage_SnapshotsPriceDurationAndCvLimitOntoTheAd()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var (employer, ad) = BuildAwaitingPaymentAd(officeId);
        var package = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = officeId, Name = "متقدمة", Level = 2,
            Price = 200, Currency = "EGP", CvViewLimit = 30, DurationDays = 20,
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build());

        var beforeConfirm = DateTime.UtcNow;
        var result = await service.ConfirmPaymentAsync(
            officeId, Guid.NewGuid(), ad.Id,
            new ConfirmAdvertisementPaymentDto { JobAdvertisementPackageId = package.Id },
            new MemoryStream([1]), "r.pdf", "application/pdf", 1);

        Assert.True(result.IsSuccess);
        var dto = result.Data!;
        Assert.Equal("Published", dto.Status);
        Assert.Equal(package.Price, dto.Payment!.Amount);
        Assert.Equal(package.Currency, dto.Payment.Currency);
        Assert.Equal(package.CvViewLimit, dto.CvViewLimit);
        Assert.Equal(0, dto.CvViewsUsed);
        Assert.NotNull(dto.PublishedAt);
        Assert.NotNull(dto.ExpiresAt);
        Assert.Equal(package.DurationDays, (dto.ExpiresAt!.Value.Date - beforeConfirm.Date).Days);
    }

    [Fact]
    public async Task ConfirmPaymentAsync_UnlimitedPackage_SnapshotsNullCvLimit()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var (employer, ad) = BuildAwaitingPaymentAd(officeId);
        var package = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = officeId, Name = "مميزة", Level = 3,
            Price = 350, Currency = "EGP", CvViewLimit = null, DurationDays = 30,
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build());

        var result = await service.ConfirmPaymentAsync(
            officeId, Guid.NewGuid(), ad.Id,
            new ConfirmAdvertisementPaymentDto { JobAdvertisementPackageId = package.Id },
            new MemoryStream([1]), "r.pdf", "application/pdf", 1);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Data!.CvViewLimit);
    }
}
