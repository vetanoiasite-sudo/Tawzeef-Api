using Microsoft.Extensions.Configuration;
using Tawzeef.Application.Common;
using Tawzeef.Application.Features.JobSeekers;
using Tawzeef.Domain.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.JobSeekers;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.JobSeekers;

/// <summary>Confirmed 2026-12-08: the office only receives a complete profile — date of birth,
/// address, location, social status, conscription (men), job category/title/level and the
/// education details for the chosen level are required; skills/summary/languages/experiences/
/// courses stay optional.</summary>
public class RequiredFieldsTests
{
    private sealed class NoCv : ICvParser
    {
        public Task<CvParseResult?> TryParseAsync(byte[] fileBytes, string contentType, CancellationToken ct = default) =>
            Task.FromResult<CvParseResult?>(null);
    }

    private static JobSeekerProfile Complete(Guid categoryId) => new()
    {
        Id = Guid.NewGuid(), UserId = Guid.NewGuid(), FullName = "باحث", NationalId = "29001011234561", MobileNumber = "010",
        Email = "a@example.com", Gender = Gender.Male, DateOfBirth = new DateOnly(1995, 3, 15), SocialStatus = SocialStatus.Single,
        Governorate = "الإسكندرية", City = "المنتزه", Address = "شارع 1",
        ConscriptionStatus = ConscriptionStatus.Completed, ConscriptionServiceRating = ConscriptionServiceRating.Good,
        DesiredCategoryId = categoryId, JobTitle = "محاسب", CareerLevel = CareerLevel.Experienced,
        EducationLevel = EducationLevel.Higher, FacultyName = "تجارة", Specialization = "محاسبة", University = "الإسكندرية", GraduationYear = 2018,
    };

    private static async Task<(AppDbContext Context, JobSeekerProfileService Service, JobSeekerProfile Profile)> ArrangeAsync(Action<JobSeekerProfile> change)
    {
        var context = InMemoryDbContextFactory.Create();
        var category = new JobCategory { Id = Guid.NewGuid(), Name = "محاسبة" };
        var profile = Complete(category.Id);
        change(profile);
        context.JobCategories.Add(category);
        context.JobSeekerProfiles.Add(profile);
        foreach (var type in JobSeekerRequiredDocuments.Types)
            context.JobSeekerDocuments.Add(new JobSeekerDocument { Id = Guid.NewGuid(), JobSeekerId = profile.Id, DocumentType = type });
        context.JobSeekerOfficeApplications.Add(new JobSeekerOfficeApplication
        {
            Id = Guid.NewGuid(), JobSeekerId = profile.Id, OfficeId = Guid.NewGuid(), ReviewStatus = JobSeekerReviewStatus.Draft,
        });
        await context.SaveChangesAsync();
        var service = new JobSeekerProfileService(new UnitOfWork(context), new FakeFileStorage(), new ConfigurationBuilder().Build(), new NoCv(), new FakeNotificationService());
        return (context, service, profile);
    }

    [Fact]
    public async Task CompleteProfile_IsSubmitted_EvenWithoutOptionalFields()
    {
        var (context, service, profile) = await ArrangeAsync(_ => { });
        var result = await service.SubmitForReviewAsync(profile.UserId);
        Assert.True(result.IsSuccess, result.ErrorMessages.FirstOrDefault());
        Assert.Equal(JobSeekerReviewStatus.Submitted, context.JobSeekerOfficeApplications.Single().ReviewStatus);
    }

    [Fact]
    public async Task MissingDateOfBirthAndAddress_IsRefused_WithTheirNames()
    {
        var (context, service, profile) = await ArrangeAsync(p => { p.DateOfBirth = null; p.Address = " "; });
        var result = await service.SubmitForReviewAsync(profile.UserId);
        Assert.Equal(ResultError.Validation, result.Error);
        Assert.Contains("تاريخ الميلاد", result.ErrorMessages[0]);
        Assert.Contains("العنوان", result.ErrorMessages[0]);
        Assert.Equal(JobSeekerReviewStatus.Draft, context.JobSeekerOfficeApplications.Single().ReviewStatus);
    }

    [Fact]
    public void EducationDetails_FollowTheChosenLevel()
    {
        var p = Complete(Guid.NewGuid());
        p.University = null;
        p.GraduationYear = null;
        Assert.Equal(["الجامعة", "سنة التخرج"], JobSeekerRequiredFields.Missing(p, "محاسبة"));

        p.EducationLevel = EducationLevel.Basic; // university/year no longer apply
        Assert.Equal(["المرحلة التعليمية"], JobSeekerRequiredFields.Missing(p, "محاسبة"));
    }

    [Fact]
    public void Conscription_OnlyForMen_AndDetailedLevel_OnlyForEngineering()
    {
        var p = Complete(Guid.NewGuid());
        p.ConscriptionServiceRating = null;
        Assert.Equal(["تقدير الخدمة العسكرية"], JobSeekerRequiredFields.Missing(p, "محاسبة"));

        p.Gender = Gender.Female;
        p.ConscriptionStatus = null;
        Assert.Empty(JobSeekerRequiredFields.Missing(p, "محاسبة"));
        Assert.Equal(["التدرج الوظيفي التفصيلي"], JobSeekerRequiredFields.Missing(p, JobCategorySeed.EngineeringCategoryName));
    }

    [Fact]
    public void OfficeEnteredWorker_NeedsNoEmail_ButEverythingElse()
    {
        var p = Complete(Guid.NewGuid());
        p.Email = null;
        Assert.Equal(["البريد الإلكتروني"], JobSeekerRequiredFields.Missing(p, "محاسبة"));
        p.EnteredByOfficeId = Guid.NewGuid();
        Assert.Empty(JobSeekerRequiredFields.Missing(p, "محاسبة"));
        p.City = null;
        Assert.Equal(["المدينة"], JobSeekerRequiredFields.Missing(p, "محاسبة"));
    }
}
