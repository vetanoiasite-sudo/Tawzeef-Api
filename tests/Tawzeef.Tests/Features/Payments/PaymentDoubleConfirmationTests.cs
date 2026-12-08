using Microsoft.Extensions.Configuration;
using Tawzeef.Application.Features.CommercialAds;
using Tawzeef.Application.Features.JobAdvertisements;
using Tawzeef.Domain.Entities.Advertisers;
using Tawzeef.Domain.Entities.CommercialAds;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.Payments;

/// <summary>Confirmed 2026-12-02: ConfirmPaymentAsync's own "is there already a payment?" check is
/// a SELECT-then-INSERT race under concurrent requests on its own — these cover the app-level
/// backstop (calling it twice sequentially must reject the second call, which also covers
/// CommercialAdReviewService.ConfirmPaymentAsync, where this check was missing entirely before
/// this fix). The actual DB-level backstop for the race itself — AdvertisementPaymentConfiguration/
/// CommercialAdPaymentConfiguration's unique index — isn't exercised here: EF Core's InMemory
/// provider (used by this test project) doesn't enforce it, so it was verified directly against
/// the real dev database instead (a second insert for the same JobAdvertisementId/CommercialAdId
/// is rejected with "Cannot insert duplicate key row...").</summary>
public class PaymentDoubleConfirmationTests
{
    private static readonly IConfiguration EmptyConfiguration = new ConfigurationBuilder().Build();
    private static readonly MemoryStream Receipt = new([1, 2, 3]);

    [Fact]
    public async Task JobAdvertisement_ConfirmPaymentAsync_CalledTwice_SecondCallReturnsConflict()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();

        var employer = new Employer { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), LegalName = "Acme", DisplayName = "Acme" };
        var package = new JobAdvertisementPackage { Id = Guid.NewGuid(), OfficeId = officeId, Name = "Basic", Price = 100, DurationDays = 15 };
        var ad = new JobAdvertisement
        {
            Id = Guid.NewGuid(),
            OfficeId = officeId,
            EmployerId = employer.Id,
            Title = "Chef",
            Status = JobAdvertisementStatus.Published,
            PublishedAt = DateTime.UtcNow,
            JobAdvertisementPackageId = package.Id,
        };
        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(uow, new FakeNotificationService(), new FakeFileStorage(), EmptyConfiguration, new NoRefundsService());

        var first = await service.ConfirmPaymentAsync(officeId, reviewerId, ad.Id, Receipt, "r.pdf", "application/pdf", 100);
        Assert.True(first.IsSuccess);

        var second = await service.ConfirmPaymentAsync(officeId, reviewerId, ad.Id, Receipt, "r.pdf", "application/pdf", 100);
        Assert.False(second.IsSuccess);
        Assert.Equal(Application.Common.ResultError.Conflict, second.Error);
    }

    [Fact]
    public async Task CommercialAd_ConfirmPaymentAsync_CalledTwice_SecondCallReturnsConflict()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();

        var advertiser = new Advertiser { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), DisplayName = "Acme Ads" };
        var package = new CommercialAdPackage { Id = Guid.NewGuid(), OfficeId = officeId, Name = "Basic", Price = 150, DurationDays = 15 };
        var ad = new CommercialAd
        {
            Id = Guid.NewGuid(),
            OfficeId = officeId,
            AdvertiserId = advertiser.Id,
            Title = "Banner",
            Status = CommercialAdStatus.ApprovedAwaitingPayment,
            CommercialAdPackageId = package.Id,
        };
        await uow.Repository<Advertiser>().AddAsync(advertiser);
        await uow.Repository<CommercialAdPackage>().AddAsync(package);
        await uow.Repository<CommercialAd>().AddAsync(ad);
        await uow.SaveChangesAsync();

        var service = new CommercialAdReviewService(uow, new FakeNotificationService(), new FakeFileStorage(), EmptyConfiguration, new NoRefundsService());

        var first = await service.ConfirmPaymentAsync(officeId, reviewerId, ad.Id, Receipt, "r.pdf", "application/pdf", 100);
        Assert.True(first.IsSuccess);

        // A true concurrent race (both requests passing the Status/existingPayment checks before
        // either SaveChangesAsync commits) would instead be stopped by
        // CommercialAdPaymentConfiguration's unique index on CommercialAdId — not exercised here
        // since EF Core's InMemory provider (used by this test project) doesn't enforce it the way
        // the real SQL Server unique index does; verified directly against the dev database
        // instead (confirmed 2026-12-02: a second insert for the same CommercialAdId/
        // JobAdvertisementId is rejected with "Cannot insert duplicate key row...").
        var second = await service.ConfirmPaymentAsync(officeId, reviewerId, ad.Id, Receipt, "r.pdf", "application/pdf", 100);
        Assert.False(second.IsSuccess);
    }
}
