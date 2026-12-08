using Microsoft.Extensions.Configuration;
using Tawzeef.Application.Features.JobAdvertisements;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.JobAdvertisements;

/// <summary>Confirmed 2026-12-03 (product owner): an ad keeps the package price it was created
/// with; only ads created after a price change pay the new price; old-price payments are flagged.</summary>
public class AgreedPackagePriceTests
{
    [Fact]
    public async Task ConfirmPayment_UsesThePriceTheAdWasCreatedWith_NotTheChangedPackagePrice()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var package = new JobAdvertisementPackage { Id = Guid.NewGuid(), OfficeId = officeId, Name = "أساسية", Price = 100, Currency = "EGP", DurationDays = 15 };
        var employer = new Employer { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), LegalName = "Acme", DisplayName = "Acme" };
        var ad = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "Chef",
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow, JobAdvertisementPackageId = package.Id,
        };
        ad.SnapshotPackage(package);       // created at 100
        package.Price = 150;               // office raises the price afterwards

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build(), new NoRefundsService());
        var result = await service.ConfirmPaymentAsync(officeId, Guid.NewGuid(), ad.Id, new MemoryStream([1]), "r.pdf", "application/pdf", 1);

        Assert.True(result.IsSuccess);
        Assert.Equal(100, result.Data!.Payment!.Amount);
        Assert.True(result.Data.Payment.IsOldPrice);
        Assert.Equal(150, result.Data.Payment.CurrentPackagePrice);
        Assert.Equal(100, result.Data.Package!.Price); // the ad shows the price it was bought at
    }

    [Fact]
    public void SamePriceAsCurrentPackage_IsNotFlaggedOld()
    {
        var package = new JobAdvertisementPackage { Price = 100, Currency = "EGP" };
        Assert.False(AgreedPackageTerms.IsOldPrice(100, "EGP", package));
        Assert.True(AgreedPackageTerms.IsOldPrice(100, "USD", package));
        Assert.False(AgreedPackageTerms.IsOldPrice(100, "EGP", null));
    }
}
