using Tawzeef.Application.Features.JobAdvertisements;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.JobAdvertisements;

/// <summary>Confirmed 2026-12-02: RenewAsync's field-copy list was written before Governorate/
/// RequiredCareerLevel/RequiredDetailedCareerLevel/RequiredComputerSkills existed on
/// JobAdvertisement and was never updated when they were added — a renewed ad silently dropped
/// all four, forcing the employer to re-enter them. These are plain employer-entered fields (same
/// category as City/EmploymentType, which were already copied), not office-assigned like
/// CategoryId, so they belong in the copy.</summary>
public class RenewalCopiesFieldsTests
{
    [Fact]
    public async Task RenewAsync_CopiesGovernorateAndRequirementFields()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var employer = new Employer { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), LegalName = "Acme", DisplayName = "Acme" };
        var expired = new JobAdvertisement
        {
            Id = Guid.NewGuid(),
            OfficeId = Guid.NewGuid(),
            EmployerId = employer.Id,
            Title = "Chef",
            Status = JobAdvertisementStatus.Expired,
            Governorate = "القاهرة",
            City = "مدينة نصر",
            RequiredCareerLevel = CareerLevel.Experienced,
            RequiredDetailedCareerLevel = DetailedCareerLevel.Senior,
            RequiredComputerSkills = true,
        };
        await uow.Repository<Employer>().AddAsync(employer);
        await uow.Repository<JobAdvertisement>().AddAsync(expired);
        await uow.SaveChangesAsync();

        var service = new JobAdvertisementService(uow, new FakeNotificationService());

        var result = await service.RenewAsync(employer.UserId, expired.Id);

        Assert.True(result.IsSuccess);
        var renewed = await uow.Repository<JobAdvertisement>().FindAsync(a => a.Id == result.Data!.Id);
        Assert.NotNull(renewed);
        Assert.Equal("القاهرة", renewed!.Governorate);
        Assert.Equal("مدينة نصر", renewed.City);
        Assert.Equal(CareerLevel.Experienced, renewed.RequiredCareerLevel);
        Assert.Equal(DetailedCareerLevel.Senior, renewed.RequiredDetailedCareerLevel);
        Assert.True(renewed.RequiredComputerSkills);
    }
}
