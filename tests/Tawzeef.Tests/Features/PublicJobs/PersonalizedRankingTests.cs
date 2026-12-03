using Tawzeef.Application.Features.PublicJobs;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.JobSeekers;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.PublicJobs;

/// <summary>Confirmed 2026-12-02: a logged-in job seeker sees the same filtered list ranked by
/// JobMatchCalculator's percent (then matched-condition count, then recency), with the match fields
/// filled in; anyone else gets plain newest-first with the match fields null.</summary>
public class PersonalizedRankingTests
{
    private static Employer NewEmployer() => new() { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), LegalName = "Acme", DisplayName = "Acme" };

    [Fact]
    public async Task SearchAsync_RequiredJobTitleMatchesSeekerTitle_OlderAdRanksAboveNewerNonMatchingOne()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var employer = NewEmployer();
        var seekerUserId = Guid.NewGuid();

        var olderMatchingAd = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "شيف مطلوب",
            RequiredJobTitle = "طباخ",
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow.AddDays(-10),
        };
        var newerNonMatchingAd = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "محاسب مطلوب",
            RequiredJobTitle = "محاسب",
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
        Assert.Equal(olderMatchingAd.Id, result.Data.Items[0].Id);
        // Ranked by percent (50% vs 0%), but the badge is hidden — the category doesn't match
        // (JobMatchCalculator.IsDisplayable, confirmed 2026-12-03).
        Assert.Null(result.Data.Items[0].MatchPercent);
        Assert.Equal(newerNonMatchingAd.Id, result.Data.Items[1].Id);
        Assert.Null(result.Data.Items[1].MatchPercent);
    }

    [Fact]
    public async Task SearchAsync_SeekerDesiredCategoryMatches_RanksAboveNonMatchingAds()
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
            CategoryId = Guid.NewGuid(), Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow,
        };
        var profile = new JobSeekerProfile
        {
            Id = Guid.NewGuid(), UserId = seekerUserId, FullName = "Ali", MobileNumber = "01000000003",
            DesiredCategoryId = categoryId,
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddRangeAsync([olderCategoryMatchAd, newerNoMatchAd]);
        await uow.Repository<JobSeekerProfile>().AddAsync(profile);
        await uow.SaveChangesAsync();

        var service = new PublicJobSearchService(uow);
        var result = await service.SearchAsync(new JobSearchQueryDto { PageIndex = 0, PageSize = 20 }, requestingUserId: seekerUserId);

        Assert.True(result.IsSuccess);
        Assert.Equal(olderCategoryMatchAd.Id, result.Data!.Items[0].Id);
        // Category-only ad: ranked first, but no "100%" badge (nothing beyond the category to show).
        Assert.Null(result.Data.Items[0].MatchPercent);
        Assert.Null(result.Data.Items[0].TotalConditions);
        Assert.Equal(newerNoMatchAd.Id, result.Data.Items[1].Id);
        Assert.Null(result.Data.Items[1].MatchPercent);
    }

    [Fact]
    public async Task SearchAsync_AnonymousCaller_FallsBackToPlainRecencyOrderWithNoMatchFields()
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
        var result = await service.SearchAsync(new JobSearchQueryDto { PageIndex = 0, PageSize = 20 });

        Assert.True(result.IsSuccess);
        Assert.Equal(newerAd.Id, result.Data!.Items[0].Id); // plain newest-first
        Assert.Equal(olderAd.Id, result.Data.Items[1].Id);
        Assert.All(result.Data.Items, i =>
        {
            Assert.Null(i.MatchPercent);
            Assert.Null(i.MatchedConditions);
            Assert.Null(i.TotalConditions);
        });
    }

    [Fact]
    public async Task SearchAsync_EqualPercent_MoreMatchedConditionsRanksFirst()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var employer = NewEmployer();
        var seekerUserId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var newerCategoryOnlyAd = new JobAdvertisement // 1/1 = 100%
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "وظيفة",
            CategoryId = categoryId, Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow,
        };
        var olderMoreConditionsAd = new JobAdvertisement // 3/3 = 100%
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "وظيفة مختلفة",
            CategoryId = categoryId, RequiredCareerLevel = CareerLevel.Experienced, RequiredComputerSkills = true,
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow.AddDays(-3),
        };
        var profile = new JobSeekerProfile
        {
            Id = Guid.NewGuid(), UserId = seekerUserId, FullName = "Ali", MobileNumber = "01000000003",
            DesiredCategoryId = categoryId, CareerLevel = CareerLevel.Manager, HasComputerSkills = true,
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddRangeAsync([newerCategoryOnlyAd, olderMoreConditionsAd]);
        await uow.Repository<JobSeekerProfile>().AddAsync(profile);
        await uow.SaveChangesAsync();

        var service = new PublicJobSearchService(uow);
        var result = await service.SearchAsync(new JobSearchQueryDto { PageIndex = 0, PageSize = 20 }, requestingUserId: seekerUserId);

        Assert.True(result.IsSuccess);
        Assert.Equal(olderMoreConditionsAd.Id, result.Data!.Items[0].Id);
        Assert.Equal(3, result.Data.Items[0].MatchedConditions);
        Assert.Equal(newerCategoryOnlyAd.Id, result.Data.Items[1].Id);
    }

    [Fact]
    public async Task SearchAsync_HigherPercentOutranksNewerAd()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var employer = NewEmployer();
        var seekerUserId = Guid.NewGuid();

        var olderCareerLevelMatchAd = new JobAdvertisement // 1/2 = 50%
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "فرصة عمل",
            RequiredCareerLevel = CareerLevel.Manager,
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow.AddDays(-5),
        };
        var newerNoMatchAd = new JobAdvertisement // 0/1 = 0%
        {
            Id = Guid.NewGuid(), OfficeId = officeId, EmployerId = employer.Id, Title = "وظيفة أخرى",
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow,
        };
        var profile = new JobSeekerProfile
        {
            Id = Guid.NewGuid(), UserId = seekerUserId, FullName = "Ali", MobileNumber = "01000000003",
            CareerLevel = CareerLevel.Manager,
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddRangeAsync([olderCareerLevelMatchAd, newerNoMatchAd]);
        await uow.Repository<JobSeekerProfile>().AddAsync(profile);
        await uow.SaveChangesAsync();

        var service = new PublicJobSearchService(uow);
        var result = await service.SearchAsync(new JobSearchQueryDto { PageIndex = 0, PageSize = 20 }, requestingUserId: seekerUserId);

        Assert.True(result.IsSuccess);
        Assert.Equal(olderCareerLevelMatchAd.Id, result.Data!.Items[0].Id);
        Assert.Null(result.Data.Items[0].MatchPercent); // seeker has no category → badge hidden
        Assert.Equal(newerNoMatchAd.Id, result.Data.Items[1].Id);
    }

    [Fact]
    public async Task SearchAsync_NothingMatches_FallsBackToRecencyOrderButStillFillsMatchFields()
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
        Assert.All(result.Data.Items, i => Assert.Null(i.MatchPercent));
    }

    [Fact]
    public async Task SearchAsync_CategoryMatchesAndAdHasConditions_ShowsBadge()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var employer = NewEmployer();
        var seekerUserId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var ad = new JobAdvertisement
        {
            Id = Guid.NewGuid(), OfficeId = Guid.NewGuid(), EmployerId = employer.Id, Title = "وظيفة",
            CategoryId = categoryId, RequiredComputerSkills = true, RequiredCareerLevel = CareerLevel.Manager,
            Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow,
        };
        var profile = new JobSeekerProfile
        {
            Id = Guid.NewGuid(), UserId = seekerUserId, FullName = "Ali", MobileNumber = "01000000003",
            DesiredCategoryId = categoryId, HasComputerSkills = true,
        };

        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(ad);
        await uow.Repository<JobSeekerProfile>().AddAsync(profile);
        await uow.SaveChangesAsync();

        var result = await new PublicJobSearchService(uow).SearchAsync(
            new JobSearchQueryDto { PageIndex = 0, PageSize = 20 }, requestingUserId: seekerUserId);

        Assert.Equal(67, result.Data!.Items[0].MatchPercent);
        Assert.Equal(2, result.Data.Items[0].MatchedConditions);
        Assert.Equal(3, result.Data.Items[0].TotalConditions);
    }
}
