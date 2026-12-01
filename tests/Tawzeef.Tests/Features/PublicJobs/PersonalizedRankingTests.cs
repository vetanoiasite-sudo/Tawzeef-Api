using Tawzeef.Application.Features.PublicJobs;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.JobSeekers;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.PublicJobs;

/// <summary>Confirmed 2026-11-26: a logged-in job seeker sees jobs matching their own profile
/// (title first, then category) ahead of everything else, regardless of publish date — reusing
/// JobTitleSynonyms and the existing DesiredCategoryId/CategoryId pairing, not a new matching
/// system.</summary>
public class PersonalizedRankingTests
{
    private static Employer NewEmployer() => new() { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), LegalName = "Acme", DisplayName = "Acme" };

    [Fact]
    public async Task SearchAsync_SeekerJobTitleMatchesAnOlderAd_ThatAdRanksAboveANewerNonMatchingOne()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var employer = NewEmployer();
        var seekerUserId = Guid.NewGuid();

        var olderMatchingAd = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "شيف مطلوب",
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow.AddDays(-10),
        };
        var newerNonMatchingAd = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "محاسب مطلوب",
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow,
        };
        var profile = new JobSeekerProfile { Id = Guid.NewGuid(), UserId = seekerUserId, FullName = "Ali", MobileNumber = "01000000003", JobTitle = "طباخ" };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddRangeAsync([olderMatchingAd, newerNonMatchingAd]);
        await uow.Repository<JobSeekerProfile>().AddAsync(profile);
        await uow.SaveChangesAsync();

        var service = new PublicJobSearchService(uow);
        var result = await service.SearchAsync(new JobSearchQueryDto { PageIndex = 0, PageSize = 20 }, requestingUserId: seekerUserId);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Data!.Items.Count);
        Assert.Equal(olderMatchingAd.Id, result.Data.Items[0].Id); // older but title-matched comes first
        Assert.Equal(newerNonMatchingAd.Id, result.Data.Items[1].Id);
    }

    [Fact]
    public async Task SearchAsync_SeekerDesiredCategoryMatches_RanksAboveNonMatchingAdsWithNoTitleOverlap()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var employer = NewEmployer();
        var seekerUserId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var olderCategoryMatchAd = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "فرصة عمل مميزة",
            CategoryId = categoryId, Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow.AddDays(-5),
        };
        var newerNoMatchAd = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "وظيفة أخرى",
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow,
        };
        var profile = new JobSeekerProfile
        {
            Id = Guid.NewGuid(), UserId = seekerUserId, FullName = "Ali", MobileNumber = "01000000003",
            DesiredCategoryId = categoryId, // no JobTitle set — category is the only signal
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddRangeAsync([olderCategoryMatchAd, newerNoMatchAd]);
        await uow.Repository<JobSeekerProfile>().AddAsync(profile);
        await uow.SaveChangesAsync();

        var service = new PublicJobSearchService(uow);
        var result = await service.SearchAsync(new JobSearchQueryDto { PageIndex = 0, PageSize = 20 }, requestingUserId: seekerUserId);

        Assert.True(result.IsSuccess);
        Assert.Equal(olderCategoryMatchAd.Id, result.Data!.Items[0].Id);
        Assert.Equal(newerNoMatchAd.Id, result.Data.Items[1].Id);
    }

    [Fact]
    public async Task SearchAsync_AnonymousCaller_FallsBackToPlainRecencyOrder()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var employer = NewEmployer();

        var olderAd = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "شيف مطلوب",
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow.AddDays(-10),
        };
        var newerAd = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "محاسب مطلوب",
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow,
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddRangeAsync([olderAd, newerAd]);
        await uow.SaveChangesAsync();

        var service = new PublicJobSearchService(uow);
        // No requestingUserId at all — anonymous visitor, same as before this feature existed.
        var result = await service.SearchAsync(new JobSearchQueryDto { PageIndex = 0, PageSize = 20 });

        Assert.True(result.IsSuccess);
        Assert.Equal(newerAd.Id, result.Data!.Items[0].Id); // plain newest-first
        Assert.Equal(olderAd.Id, result.Data.Items[1].Id);
    }

    [Fact]
    public async Task SearchAsync_SeveralWeakerSignalsMatch_OutranksAnAdThatOnlyMatchesTheStrongestSignal()
    {
        // Confirmed 2026-12-02: the ranking is a cumulative score, not a strict title-first
        // priority order — an ad matching on several of the newer structured fields (career
        // level, detailed level, computer skills) can outrank one that only matches the job
        // seeker's typed title, once enough weaker signals stack up.
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var employer = NewEmployer();
        var seekerUserId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var titleOnlyMatchAd = new JobAdvertisement // score 3 (title only)
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "شيف مطلوب",
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow,
        };
        var manyWeakSignalsAd = new JobAdvertisement // score 2+1+1+1 = 5 (category, both career levels, computer skills)
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "وظيفة مختلفة تمامًا",
            CategoryId = categoryId, RequiredCareerLevel = CareerLevel.Experienced,
            RequiredDetailedCareerLevel = DetailedCareerLevel.MidLevel, RequiredComputerSkills = true,
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow,
        };
        var profile = new JobSeekerProfile
        {
            Id = Guid.NewGuid(), UserId = seekerUserId, FullName = "Ali", MobileNumber = "01000000003",
            JobTitle = "طباخ", DesiredCategoryId = categoryId, CareerLevel = CareerLevel.Experienced,
            DetailedCareerLevel = DetailedCareerLevel.MidLevel, HasComputerSkills = true,
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddRangeAsync([titleOnlyMatchAd, manyWeakSignalsAd]);
        await uow.Repository<JobSeekerProfile>().AddAsync(profile);
        await uow.SaveChangesAsync();

        var service = new PublicJobSearchService(uow);
        var result = await service.SearchAsync(new JobSearchQueryDto { PageIndex = 0, PageSize = 20 }, requestingUserId: seekerUserId);

        Assert.True(result.IsSuccess);
        Assert.Equal(manyWeakSignalsAd.Id, result.Data!.Items[0].Id);
        Assert.Equal(titleOnlyMatchAd.Id, result.Data.Items[1].Id);
    }

    [Fact]
    public async Task SearchAsync_SeekerCareerLevelMatches_RanksAboveNonMatchingAdWhenItsTheOnlySignalSet()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var employer = NewEmployer();
        var seekerUserId = Guid.NewGuid();

        var olderCareerLevelMatchAd = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "فرصة عمل",
            RequiredCareerLevel = CareerLevel.Manager,
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow.AddDays(-5),
        };
        var newerNoMatchAd = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "وظيفة أخرى",
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow,
        };
        var profile = new JobSeekerProfile
        {
            Id = Guid.NewGuid(), UserId = seekerUserId, FullName = "Ali", MobileNumber = "01000000003",
            CareerLevel = CareerLevel.Manager, // no JobTitle/DesiredCategoryId — career level is the only signal
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddRangeAsync([olderCareerLevelMatchAd, newerNoMatchAd]);
        await uow.Repository<JobSeekerProfile>().AddAsync(profile);
        await uow.SaveChangesAsync();

        var service = new PublicJobSearchService(uow);
        var result = await service.SearchAsync(new JobSearchQueryDto { PageIndex = 0, PageSize = 20 }, requestingUserId: seekerUserId);

        Assert.True(result.IsSuccess);
        Assert.Equal(olderCareerLevelMatchAd.Id, result.Data!.Items[0].Id);
        Assert.Equal(newerNoMatchAd.Id, result.Data.Items[1].Id);
    }

    [Fact]
    public async Task SearchAsync_SeekerProfileHasNeitherSignalSet_FallsBackToPlainRecencyOrder()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var employer = NewEmployer();
        var seekerUserId = Guid.NewGuid();

        var olderAd = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "شيف مطلوب",
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow.AddDays(-10),
        };
        var newerAd = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "محاسب مطلوب",
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow,
        };
        var profile = new JobSeekerProfile { Id = Guid.NewGuid(), UserId = seekerUserId, FullName = "Ali", MobileNumber = "01000000003" };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddRangeAsync([olderAd, newerAd]);
        await uow.Repository<JobSeekerProfile>().AddAsync(profile);
        await uow.SaveChangesAsync();

        var service = new PublicJobSearchService(uow);
        var result = await service.SearchAsync(new JobSearchQueryDto { PageIndex = 0, PageSize = 20 }, requestingUserId: seekerUserId);

        Assert.True(result.IsSuccess);
        Assert.Equal(newerAd.Id, result.Data!.Items[0].Id);
        Assert.Equal(olderAd.Id, result.Data.Items[1].Id);
    }
}
