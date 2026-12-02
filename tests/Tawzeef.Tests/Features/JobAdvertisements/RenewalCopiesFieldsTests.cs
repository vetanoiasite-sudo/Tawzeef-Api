using Tawzeef.Application.Features.JobAdvertisements;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.JobAdvertisements;

/// <summary>Confirmed 2026-12-02: RenewAsync's field-copy list once silently dropped newly added
/// fields. Since the category is now the employer's own pick, the renewal carries over the category,
/// every Required* field and the language requirement rows too.</summary>
public class RenewalCopiesFieldsTests
{
    [Fact]
    public async Task RenewAsync_CopiesGovernorateCategoryAndEveryRequirementField()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var employer = new Employer { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), LegalName = "Acme", DisplayName = "Acme" };
        var categoryId = Guid.NewGuid();
        var expired = new JobAdvertisement
        {
            Id = Guid.NewGuid(),
            OfficeId = Guid.NewGuid(),
            EmployerId = employer.Id,
            Title = "Chef",
            Status = JobAdvertisementStatus.Expired,
            Governorate = "القاهرة",
            City = "مدينة نصر",
            CategoryId = categoryId,
            RequiredJobTitle = "طباخ",
            RequiredCareerLevel = CareerLevel.Experienced,
            RequiredDetailedCareerLevel = DetailedCareerLevel.Senior,
            RequiredComputerSkills = true,
            RequiredEducationLevel = RequiredEducationLevel.Higher,
            RequiredMinYearsOfExperience = 3,
            RequiredConscription = ConscriptionRequirement.CompletedOrExempted,
            MatchNotificationsSentAt = DateTime.UtcNow.AddDays(-30),
        };
        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(expired);
        await uow.Repository<JobAdvertisementLanguageRequirement>().AddRangeAsync(
        [
            new() { Id = Guid.NewGuid(), JobAdvertisementId = expired.Id, LanguageCode = LanguageCode.English, MinLevel = LanguageProficiencyLevel.Good },
            new() { Id = Guid.NewGuid(), JobAdvertisementId = expired.Id, LanguageCode = LanguageCode.French, MinLevel = LanguageProficiencyLevel.Fair },
        ]);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementService(uow, new FakeNotificationService());

        var result = await service.RenewAsync(employer.UserId, expired.Id);

        Assert.True(result.IsSuccess);
        var renewed = await uow.Repository<JobAdvertisement>().FindAsync(a => a.Id == result.Data!.Id);
        Assert.NotNull(renewed);
        Assert.Equal("القاهرة", renewed!.Governorate);
        Assert.Equal("مدينة نصر", renewed.City);
        Assert.Equal(categoryId, renewed.CategoryId);
        Assert.Equal("طباخ", renewed.RequiredJobTitle);
        Assert.Equal(CareerLevel.Experienced, renewed.RequiredCareerLevel);
        Assert.Equal(DetailedCareerLevel.Senior, renewed.RequiredDetailedCareerLevel);
        Assert.True(renewed.RequiredComputerSkills);
        Assert.Equal(RequiredEducationLevel.Higher, renewed.RequiredEducationLevel);
        Assert.Equal(3, renewed.RequiredMinYearsOfExperience);
        Assert.Equal(ConscriptionRequirement.CompletedOrExempted, renewed.RequiredConscription);
        Assert.Null(renewed.MatchNotificationsSentAt); // a renewal is a new ad — it notifies again on approval

        var renewedLanguages = await uow.Repository<JobAdvertisementLanguageRequirement>().ListAsync(l => l.JobAdvertisementId == renewed.Id);
        Assert.Equal(2, renewedLanguages.Count);
        Assert.Contains(renewedLanguages, l => l.LanguageCode == LanguageCode.English && l.MinLevel == LanguageProficiencyLevel.Good);
        Assert.Contains(renewedLanguages, l => l.LanguageCode == LanguageCode.French && l.MinLevel == LanguageProficiencyLevel.Fair);
        Assert.Equal(2, result.Data!.RequiredLanguages.Count);

        var originalLanguages = await uow.Repository<JobAdvertisementLanguageRequirement>().ListAsync(l => l.JobAdvertisementId == expired.Id);
        Assert.Equal(2, originalLanguages.Count);
    }
}
