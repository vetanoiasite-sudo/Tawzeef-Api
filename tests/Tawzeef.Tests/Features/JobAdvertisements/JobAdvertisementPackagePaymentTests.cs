using Microsoft.Extensions.Configuration;
using Tawzeef.Application.Features.JobAdvertisements;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.JobAdvertisements;

/// <summary>peppy-greeting-lighthouse.md's plan: the employer picks the package at creation time
/// and ApproveAsync publishes immediately, snapshotting duration/CV-limit from it — so by the time
/// ConfirmPaymentAsync runs, the ad is already Published and already carries its
/// JobAdvertisementPackageId. ConfirmPaymentAsync only records the payment (amount/currency read
/// from that same package) and no longer touches Status/PublishedAt/ExpiresAt/CvViewLimit.</summary>
public class JobAdvertisementPackagePaymentTests
{
    private static (Employer Employer, JobAdvertisement Ad) BuildPublishedAd(Guid officeId, Guid? packageId)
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
            Status = JobAdvertisementStatus.Published,
            JobAdvertisementPackageId = packageId,
            PublishedAt = DateTime.UtcNow,
        };
        return (employer, ad);
    }

    [Fact]
    public async Task ConfirmPaymentAsync_AdNeverPublished_ReturnsConflict()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var package = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = officeId, Name = "متقدمة", Level = 2,
            Price = 200, Currency = "EGP", CvViewLimit = 30, DurationDays = 20,
        };
        var (employer, ad) = BuildPublishedAd(officeId, package.Id);
        ad.Status = JobAdvertisementStatus.UnderReview;
        ad.PublishedAt = null; // still in its first review — nothing to pay for yet

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build(), new NoRefundsService());

        var result = await service.ConfirmPaymentAsync(
            officeId, Guid.NewGuid(), ad.Id, new MemoryStream([1]), "r.pdf", "application/pdf", 1);

        Assert.False(result.IsSuccess);
        Assert.Equal(Application.Common.ResultError.Conflict, result.Error);
    }

    /// <summary>Confirmed 2026-12-03: payment only unlocks applicant data, so it must still be
    /// recordable after the ad ended — it used to be refused for anything but Published.</summary>
    [Theory]
    [InlineData(JobAdvertisementStatus.Expired)]
    [InlineData(JobAdvertisementStatus.Closed)]
    [InlineData(JobAdvertisementStatus.Paused)]
    public async Task ConfirmPaymentAsync_PreviouslyPublishedAd_IsAccepted(JobAdvertisementStatus status)
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var package = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = officeId, Name = "متقدمة", Level = 2,
            Price = 200, Currency = "EGP", CvViewLimit = 30, DurationDays = 20,
        };
        var (employer, ad) = BuildPublishedAd(officeId, package.Id);
        ad.Status = status;

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build(), new NoRefundsService());

        var result = await service.ConfirmPaymentAsync(
            officeId, Guid.NewGuid(), ad.Id, new MemoryStream([1]), "r.pdf", "application/pdf", 1);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task ConfirmPaymentAsync_AlreadyPaid_ReturnsConflict()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var package = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = officeId, Name = "متقدمة", Level = 2,
            Price = 200, Currency = "EGP", CvViewLimit = 30, DurationDays = 20,
        };
        var (employer, ad) = BuildPublishedAd(officeId, package.Id);
        var existingPayment = new AdvertisementPayment
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, JobAdvertisementId = ad.Id,
            Amount = package.Price, Currency = package.Currency, PaymentStatus = PaymentStatus.Paid,
            PaymentMethod = "Manual", PaidAt = DateTime.UtcNow, RecordedBy = Guid.NewGuid(),
            ReceiptStorageKey = "k", ReceiptOriginalFileName = "r.pdf", ReceiptContentType = "application/pdf",
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.Repository<AdvertisementPayment>().AddAsync(existingPayment);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build(), new NoRefundsService());

        var result = await service.ConfirmPaymentAsync(
            officeId, Guid.NewGuid(), ad.Id, new MemoryStream([1]), "r.pdf", "application/pdf", 1);

        Assert.False(result.IsSuccess);
        Assert.Equal(Application.Common.ResultError.Conflict, result.Error);
    }

    [Fact]
    public async Task ConfirmPaymentAsync_AdHasNoPackage_ReturnsNotFound()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var (employer, ad) = BuildPublishedAd(officeId, packageId: null);

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build(), new NoRefundsService());

        var result = await service.ConfirmPaymentAsync(
            officeId, Guid.NewGuid(), ad.Id, new MemoryStream([1]), "r.pdf", "application/pdf", 1);

        Assert.False(result.IsSuccess);
        Assert.Equal(Application.Common.ResultError.NotFound, result.Error);
    }

    [Fact]
    public async Task ConfirmPaymentAsync_ValidPackage_RecordsPaymentWithoutTouchingPublishFields()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var package = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = officeId, Name = "متقدمة", Level = 2,
            Price = 200, Currency = "EGP", CvViewLimit = 30, DurationDays = 20,
        };
        var (employer, ad) = BuildPublishedAd(officeId, package.Id);
        ad.CvViewLimit = package.CvViewLimit;
        ad.ExpiresAt = ad.PublishedAt!.Value.AddDays(package.DurationDays);
        var expectedExpiresAt = ad.ExpiresAt;

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build(), new NoRefundsService());

        var result = await service.ConfirmPaymentAsync(
            officeId, Guid.NewGuid(), ad.Id, new MemoryStream([1]), "r.pdf", "application/pdf", 1);

        Assert.True(result.IsSuccess);
        var dto = result.Data!;
        Assert.Equal("Published", dto.Status);
        Assert.Equal(package.Price, dto.Payment!.Amount);
        Assert.Equal(package.Currency, dto.Payment.Currency);
        Assert.Equal(package.CvViewLimit, dto.CvViewLimit);
        Assert.Equal(0, dto.CvViewsUsed);
        Assert.Equal(expectedExpiresAt, dto.ExpiresAt);
    }

    [Fact]
    public async Task ConfirmPaymentAsync_UnlimitedPackage_LeavesNullCvLimit()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var package = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = officeId, Name = "مميزة", Level = 3,
            Price = 350, Currency = "EGP", CvViewLimit = null, DurationDays = 30,
        };
        var (employer, ad) = BuildPublishedAd(officeId, package.Id);
        ad.CvViewLimit = package.CvViewLimit;

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build(), new NoRefundsService());

        var result = await service.ConfirmPaymentAsync(
            officeId, Guid.NewGuid(), ad.Id, new MemoryStream([1]), "r.pdf", "application/pdf", 1);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Data!.CvViewLimit);
    }

    private static (Employer Employer, JobAdvertisement Ad) BuildUnderReviewAd(
        Guid officeId, Guid categoryId, JobAdvertisementPackage? package)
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
            Status = JobAdvertisementStatus.UnderReview,
            CategoryId = categoryId,
            JobAdvertisementPackageId = package?.Id,
            // Snapshotted at creation time, same as the real JobAdvertisementService.CreateAsync
            // flow — ApproveAsync never (re)sets this, it only sets PublishedAt/ExpiresAt.
            CvViewLimit = package?.CvViewLimit,
        };
        return (employer, ad);
    }

    [Fact]
    public async Task ApproveAsync_AdHasNoPackage_ReturnsInvalid()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var category = new JobCategory { Id = Guid.NewGuid(), Name = "Chefs" };
        var (employer, ad) = BuildUnderReviewAd(officeId, category.Id, package: null);

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobCategory>().AddAsync(category);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build(), new NoRefundsService());

        var result = await service.ApproveAsync(officeId, Guid.NewGuid(), ad.Id);

        Assert.False(result.IsSuccess);
        Assert.Equal(Application.Common.ResultError.Validation, result.Error);
    }

    [Fact]
    public async Task ApproveAsync_ValidPackage_PublishesImmediatelyAndSnapshotsDurationAndCvLimit()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var category = new JobCategory { Id = Guid.NewGuid(), Name = "Chefs" };
        var package = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = officeId, Name = "متقدمة", Level = 2,
            Price = 200, Currency = "EGP", CvViewLimit = 30, DurationDays = 20,
        };
        var (employer, ad) = BuildUnderReviewAd(officeId, category.Id, package);

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobCategory>().AddAsync(category);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build(), new NoRefundsService());

        var beforeApprove = DateTime.UtcNow;
        var result = await service.ApproveAsync(officeId, Guid.NewGuid(), ad.Id);

        Assert.True(result.IsSuccess);
        var dto = result.Data!;
        Assert.Equal("Published", dto.Status);
        Assert.Null(dto.Payment);
        Assert.Equal(package.CvViewLimit, dto.CvViewLimit);
        Assert.Equal(0, dto.CvViewsUsed);
        Assert.NotNull(dto.PublishedAt);
        Assert.NotNull(dto.ExpiresAt);
        Assert.Equal(package.DurationDays, (dto.ExpiresAt!.Value.Date - beforeApprove.Date).Days);
    }

    [Fact]
    public async Task ListQueueAsync_AwaitingPaymentOnly_ExcludesPublishedAdsAlreadyPaid()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var package = new JobAdvertisementPackage
        {
            Id = Guid.NewGuid(), OfficeId = officeId, Name = "أساسية", Level = 1,
            Price = 100, Currency = "EGP", CvViewLimit = 10, DurationDays = 15,
        };
        var (unpaidEmployer, unpaidAd) = BuildPublishedAd(officeId, package.Id);
        var (paidEmployer, paidAd) = BuildPublishedAd(officeId, package.Id);
        var payment = new AdvertisementPayment
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = paidEmployer.Id, JobAdvertisementId = paidAd.Id,
            Amount = package.Price, Currency = package.Currency, PaymentStatus = PaymentStatus.Paid,
            PaymentMethod = "Manual", PaidAt = DateTime.UtcNow, RecordedBy = Guid.NewGuid(),
            ReceiptStorageKey = "k", ReceiptOriginalFileName = "r.pdf", ReceiptContentType = "application/pdf",
        };

        await uow.Repository<Employer>().AddAsync(unpaidEmployer);
        await uow.Repository<Employer>().AddAsync(paidEmployer);
        await uow.Repository<JobAdvertisementPackage>().AddAsync(package);
        await uow.Repository<JobAdvertisement>().AddAsync(unpaidAd);
        await uow.Repository<JobAdvertisement>().AddAsync(paidAd);
        await uow.Repository<AdvertisementPayment>().AddAsync(payment);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementReviewService(
            uow, new FakeNotificationService(), new FakeFileStorage(), new ConfigurationBuilder().Build(), new NoRefundsService());

        var result = await service.ListQueueAsync(
            officeId, new JobAdvertisementQueryDto { Status = JobAdvertisementStatus.Published, AwaitingPaymentOnly = true, PageSize = 20 });

        Assert.True(result.IsSuccess);
        var ids = result.Data!.Items.Select(i => i.Id).ToList();
        Assert.Contains(unpaidAd.Id, ids);
        Assert.DoesNotContain(paidAd.Id, ids);
    }
}
