using Tawzeef.Application.Features.JobApplications;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.JobApplications;
using Tawzeef.Domain.Entities.JobSeekers;
using Tawzeef.Domain.Entities.Offices;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.JobApplications;

/// <summary>peppy-greeting-lighthouse.md's plan: "N CVs" means N distinct candidates unlocked —
/// re-opening an already-unlocked candidate's CV is free, and the cap is enforced only against a
/// never-before-opened candidate.</summary>
public class CvQuotaTests
{
    private static (Employer Employer, JobAdvertisement Ad) BuildPaidAd(Guid officeId, int? cvViewLimit, int cvViewsUsed = 0)
    {
        var employer = new Employer { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), LegalName = "Acme", DisplayName = "Acme" };
        var ad = new JobAdvertisement
        {
            Id = Guid.NewGuid(),
            OfficeId = officeId,
            EmployerId = employer.Id,
            Title = "Chef",
            Status = JobAdvertisementStatus.Published,
            CvViewLimit = cvViewLimit,
            CvViewsUsed = cvViewsUsed,
        };
        return (employer, ad);
    }

    private static (JobSeekerProfile JobSeeker, JobApplication Application, JobSeekerDocument Cv) BuildApplicant(Guid officeId, Guid adId, DateTime? cvViewedAt = null)
    {
        var jobSeeker = new JobSeekerProfile { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), FullName = "Ali", MobileNumber = "01000000003" };
        var application = new JobApplication
        {
            Id = Guid.NewGuid(),
            OfficeId = officeId,
            JobAdvertisementId = adId,
            JobSeekerId = jobSeeker.Id,
            CvViewedAt = cvViewedAt,
        };
        var cv = new JobSeekerDocument
        {
            Id = Guid.NewGuid(),
            JobSeekerId = jobSeeker.Id,
            DocumentType = JobSeekerDocumentType.Cv,
            SecureFileReference = "cv-key",
            OriginalFileName = "ali-cv.pdf",
            MimeType = "application/pdf",
            ReviewStatus = DocumentReviewStatus.Approved,
        };
        return (jobSeeker, application, cv);
    }

    private static AdvertisementPayment BuildPayment(Guid officeId, Guid employerId, Guid adId) => new()
    {
        Id = Guid.NewGuid(),
        OfficeId = officeId,
        EmployerId = employerId,
        JobAdvertisementId = adId,
        Amount = 200,
        PaymentStatus = PaymentStatus.Paid,
        PaidAt = DateTime.UtcNow,
        RecordedBy = Guid.NewGuid(),
    };

    [Fact]
    public async Task GetCvAsync_FirstOpenOfANewCandidate_IncrementsUsageAndStampsViewedAt()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var (employer, ad) = BuildPaidAd(officeId, cvViewLimit: 15, cvViewsUsed: 3);
        var (jobSeeker, application, cv) = BuildApplicant(officeId, ad.Id);

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.Repository<JobSeekerProfile>().AddAsync(jobSeeker);
        await uow.Repository<JobApplication>().AddAsync(application);
        await uow.Repository<JobSeekerDocument>().AddAsync(cv);
        // Per-office review (2026-12-03): the CV is approved by the ad's own office.
        await uow.Repository<DocumentOfficeReview>().AddAsync(new DocumentOfficeReview { Id = Guid.NewGuid(), DocumentId = cv.Id, OfficeId = application.OfficeId, ReviewStatus = DocumentReviewStatus.Approved });
        await uow.Repository<AdvertisementPayment>().AddAsync(BuildPayment(officeId, employer.Id, ad.Id));
        await uow.SaveChangesAsync();

        var service = new ApplicantReviewService(uow, new FakeFileStorage(), new FakeNotificationService());
        var result = await service.GetCvAsync(employer.UserId, application.Id);

        Assert.True(result.IsSuccess);
        var reloadedAd = await uow.Repository<JobAdvertisement>().GetByIdAsync(ad.Id);
        var reloadedApplication = await uow.Repository<JobApplication>().GetByIdAsync(application.Id);
        Assert.Equal(4, reloadedAd!.CvViewsUsed);
        Assert.NotNull(reloadedApplication!.CvViewedAt);
    }

    [Fact]
    public async Task GetCvAsync_ReopeningAlreadyUnlockedCandidate_DoesNotConsumeQuotaAndStillSucceeds()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        // Quota already exhausted (15/15) — but this specific candidate was already unlocked before.
        var (employer, ad) = BuildPaidAd(officeId, cvViewLimit: 15, cvViewsUsed: 15);
        var (jobSeeker, application, cv) = BuildApplicant(officeId, ad.Id, cvViewedAt: DateTime.UtcNow.AddDays(-1));

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.Repository<JobSeekerProfile>().AddAsync(jobSeeker);
        await uow.Repository<JobApplication>().AddAsync(application);
        await uow.Repository<JobSeekerDocument>().AddAsync(cv);
        // Per-office review (2026-12-03): the CV is approved by the ad's own office.
        await uow.Repository<DocumentOfficeReview>().AddAsync(new DocumentOfficeReview { Id = Guid.NewGuid(), DocumentId = cv.Id, OfficeId = application.OfficeId, ReviewStatus = DocumentReviewStatus.Approved });
        await uow.Repository<AdvertisementPayment>().AddAsync(BuildPayment(officeId, employer.Id, ad.Id));
        await uow.SaveChangesAsync();

        var service = new ApplicantReviewService(uow, new FakeFileStorage(), new FakeNotificationService());
        var result = await service.GetCvAsync(employer.UserId, application.Id);

        Assert.True(result.IsSuccess);
        var reloadedAd = await uow.Repository<JobAdvertisement>().GetByIdAsync(ad.Id);
        Assert.Equal(15, reloadedAd!.CvViewsUsed); // unchanged — the re-open was free
    }

    [Fact]
    public async Task GetCvAsync_QuotaExhausted_NewCandidateIsForbidden()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var (employer, ad) = BuildPaidAd(officeId, cvViewLimit: 15, cvViewsUsed: 15);
        var (jobSeeker, application, cv) = BuildApplicant(officeId, ad.Id); // never opened before

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.Repository<JobSeekerProfile>().AddAsync(jobSeeker);
        await uow.Repository<JobApplication>().AddAsync(application);
        await uow.Repository<JobSeekerDocument>().AddAsync(cv);
        // Per-office review (2026-12-03): the CV is approved by the ad's own office.
        await uow.Repository<DocumentOfficeReview>().AddAsync(new DocumentOfficeReview { Id = Guid.NewGuid(), DocumentId = cv.Id, OfficeId = application.OfficeId, ReviewStatus = DocumentReviewStatus.Approved });
        await uow.Repository<AdvertisementPayment>().AddAsync(BuildPayment(officeId, employer.Id, ad.Id));
        await uow.SaveChangesAsync();

        var service = new ApplicantReviewService(uow, new FakeFileStorage(), new FakeNotificationService());
        var result = await service.GetCvAsync(employer.UserId, application.Id);

        Assert.False(result.IsSuccess);
        Assert.Equal(Application.Common.ResultError.Forbidden, result.Error);
    }

    [Fact]
    public async Task GetCvAsync_CvNotYetApproved_ReturnsNotFound()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var (employer, ad) = BuildPaidAd(officeId, cvViewLimit: 15, cvViewsUsed: 3);
        var (jobSeeker, application, cv) = BuildApplicant(officeId, ad.Id);
        cv.ReviewStatus = DocumentReviewStatus.Pending; // confirmed 2026-12-02: never shown to the employer until an office approves it

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.Repository<JobSeekerProfile>().AddAsync(jobSeeker);
        await uow.Repository<JobApplication>().AddAsync(application);
        await uow.Repository<JobSeekerDocument>().AddAsync(cv);
        // Another office approved the shared CV, but the ad's own office hasn't — still hidden
        // (per-office review, 2026-12-03).
        await uow.Repository<DocumentOfficeReview>().AddAsync(new DocumentOfficeReview { Id = Guid.NewGuid(), DocumentId = cv.Id, OfficeId = Guid.NewGuid(), ReviewStatus = DocumentReviewStatus.Approved });
        await uow.Repository<AdvertisementPayment>().AddAsync(BuildPayment(officeId, employer.Id, ad.Id));
        await uow.SaveChangesAsync();

        var service = new ApplicantReviewService(uow, new FakeFileStorage(), new FakeNotificationService());
        var result = await service.GetCvAsync(employer.UserId, application.Id);

        Assert.False(result.IsSuccess);
        Assert.Equal(Application.Common.ResultError.NotFound, result.Error);
    }

    [Fact]
    public async Task GetCvAsync_UnlimitedPackage_NeverBlocksEvenAfterManyViews()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var (employer, ad) = BuildPaidAd(officeId, cvViewLimit: null, cvViewsUsed: 999);
        var (jobSeeker, application, cv) = BuildApplicant(officeId, ad.Id);

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.Repository<JobSeekerProfile>().AddAsync(jobSeeker);
        await uow.Repository<JobApplication>().AddAsync(application);
        await uow.Repository<JobSeekerDocument>().AddAsync(cv);
        // Per-office review (2026-12-03): the CV is approved by the ad's own office.
        await uow.Repository<DocumentOfficeReview>().AddAsync(new DocumentOfficeReview { Id = Guid.NewGuid(), DocumentId = cv.Id, OfficeId = application.OfficeId, ReviewStatus = DocumentReviewStatus.Approved });
        await uow.Repository<AdvertisementPayment>().AddAsync(BuildPayment(officeId, employer.Id, ad.Id));
        await uow.SaveChangesAsync();

        var service = new ApplicantReviewService(uow, new FakeFileStorage(), new FakeNotificationService());
        var result = await service.GetCvAsync(employer.UserId, application.Id);

        Assert.True(result.IsSuccess);
    }
}
