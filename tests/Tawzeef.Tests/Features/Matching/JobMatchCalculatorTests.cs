using Tawzeef.Application.Features.Matching;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.JobSeekers;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Tests.Features.Matching;

/// <summary>Confirmed 2026-12-02: JobMatchCalculator is the single source of truth for both job-list
/// ranking and the approval notification — a condition counts only when the ad specifies it, the
/// category always counts, and every ordinal requirement is "at least".</summary>
public class JobMatchCalculatorTests
{
    private static readonly Guid CategoryId = Guid.NewGuid();

    private static JobAdvertisement Ad() => new() { Id = Guid.NewGuid(), Title = "Job", CategoryId = CategoryId };

    private static JobSeekerProfile Seeker() => new() { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), DesiredCategoryId = CategoryId };

    private static JobMatchResult Calc(
        JobAdvertisement ad, JobSeekerProfile seeker,
        IReadOnlyCollection<JobAdvertisementLanguageRequirement>? adLanguages = null,
        IReadOnlyCollection<JobSeekerLanguage>? seekerLanguages = null,
        IReadOnlyCollection<JobSeekerExperience>? experiences = null) =>
        JobMatchCalculator.Calculate(ad, adLanguages ?? [], seeker, seekerLanguages ?? [], experiences ?? []);

    private static JobSeekerLanguage Language(LanguageCode code, params LanguageProficiencyLevel[] levels) => new()
    {
        Id = Guid.NewGuid(), LanguageCode = code,
        ReadingLevel = levels[0], WritingLevel = levels[1], ListeningLevel = levels[2], SpeakingLevel = levels[3],
    };

    private static JobAdvertisementLanguageRequirement Requirement(LanguageCode code, LanguageProficiencyLevel minLevel) =>
        new() { Id = Guid.NewGuid(), LanguageCode = code, MinLevel = minLevel };

    private static JobSeekerExperience Experience(DateOnly start, DateOnly? end) =>
        new() { Id = Guid.NewGuid(), CompanyName = "Co", JobTitle = "T", StartDate = start, EndDate = end };

    [Fact]
    public void YearsOfExperience_OngoingJob_CountsUpToToday()
    {
        var ad = Ad();
        ad.RequiredExperience = ExperienceRange.ThreeToFiveYears;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var ongoingFourYears = new[] { Experience(today.AddYears(-4), null) };
        Assert.Equal(new JobMatchResult(2, 2, 100), Calc(ad, Seeker(), experiences: ongoingFourYears));

        var ongoingOneYear = new[] { Experience(today.AddYears(-1), null) };
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, Seeker(), experiences: ongoingOneYear));
    }

    [Fact]
    public void IsDisplayable_OnlyWhenCategoryMatchesAndAdHasAnotherCondition()
    {
        var categoryOnlyAd = Ad();
        var seeker = Seeker();
        Assert.False(JobMatchCalculator.IsDisplayable(categoryOnlyAd, seeker, Calc(categoryOnlyAd, seeker)));

        var adWithCondition = Ad();
        adWithCondition.RequiredComputerSkills = true;
        Assert.True(JobMatchCalculator.IsDisplayable(adWithCondition, seeker, Calc(adWithCondition, seeker)));

        var otherCategorySeeker = Seeker();
        otherCategorySeeker.DesiredCategoryId = Guid.NewGuid();
        Assert.False(JobMatchCalculator.IsDisplayable(adWithCondition, otherCategorySeeker, Calc(adWithCondition, otherCategorySeeker)));
    }

    [Fact]
    public void CategoryOnly_Matching_Is100Percent()
    {
        Assert.Equal(new JobMatchResult(1, 1, 100), Calc(Ad(), Seeker()));
    }

    [Fact]
    public void CategoryOnly_NotMatching_Is0Percent()
    {
        var seeker = Seeker();
        seeker.DesiredCategoryId = Guid.NewGuid();
        Assert.Equal(new JobMatchResult(0, 1, 0), Calc(Ad(), seeker));
    }

    [Fact]
    public void AdWithoutCategory_CategoryStillCountsButNeverMatches()
    {
        var ad = Ad();
        ad.CategoryId = null;
        var seeker = Seeker();
        seeker.DesiredCategoryId = null;
        Assert.Equal(new JobMatchResult(0, 1, 0), Calc(ad, seeker));
    }

    [Fact]
    public void UnspecifiedRequirements_AreNotCounted()
    {
        var ad = Ad();
        ad.RequiredJobTitle = "  ";
        ad.RequiredComputerSkills = false;
        ad.RequiredExperience = ExperienceRange.NoExperience;
        ad.Governorate = "";
        var seeker = Seeker();

        Assert.Equal(1, Calc(ad, seeker).Total);
    }

    [Fact]
    public void JobTitle_CountedWhenSet_MatchesTrimmedOrdinal()
    {
        var ad = Ad();
        ad.RequiredJobTitle = " طباخ ";
        var seeker = Seeker();
        seeker.JobTitle = "طباخ";
        Assert.Equal(new JobMatchResult(2, 2, 100), Calc(ad, seeker));

        seeker.JobTitle = "محاسب";
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker));
    }

    [Fact]
    public void CareerLevel_IsAtLeast()
    {
        var ad = Ad();
        ad.RequiredCareerLevel = CareerLevel.Experienced;
        var seeker = Seeker();

        seeker.CareerLevel = CareerLevel.Manager;
        Assert.Equal(2, Calc(ad, seeker).Matched);

        seeker.CareerLevel = CareerLevel.Student;
        Assert.Equal(1, Calc(ad, seeker).Matched);

        seeker.CareerLevel = null;
        Assert.Equal(1, Calc(ad, seeker).Matched);
    }

    [Fact]
    public void CareerLevel_UnspecifiedRequirement_IsNotCounted()
    {
        var ad = Ad();
        ad.RequiredCareerLevel = CareerLevel.Unspecified;
        var seeker = Seeker();
        seeker.CareerLevel = CareerLevel.Manager;
        Assert.Equal(1, Calc(ad, seeker).Total);
    }

    [Fact]
    public void CareerLevel_UnspecifiedSeeker_NeverMatches()
    {
        var ad = Ad();
        ad.RequiredCareerLevel = CareerLevel.Student;
        var seeker = Seeker();
        seeker.CareerLevel = CareerLevel.Unspecified; // numerically highest, but means "not set"
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker));
    }

    [Fact]
    public void DetailedCareerLevel_IsAtLeast()
    {
        var ad = Ad();
        ad.RequiredDetailedCareerLevel = DetailedCareerLevel.Senior;
        var seeker = Seeker();

        seeker.DetailedCareerLevel = DetailedCareerLevel.TeamLead;
        Assert.Equal(new JobMatchResult(2, 2, 100), Calc(ad, seeker));

        seeker.DetailedCareerLevel = DetailedCareerLevel.Junior;
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker));

        seeker.DetailedCareerLevel = null;
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker));
    }

    [Fact]
    public void Education_PostgraduateSatisfiesHigher()
    {
        var ad = Ad();
        ad.RequiredEducationLevel = RequiredEducationLevel.Higher;
        var seeker = Seeker();
        seeker.EducationLevel = EducationLevel.Postgraduate;
        Assert.Equal(new JobMatchResult(2, 2, 100), Calc(ad, seeker));
    }

    [Fact]
    public void Education_BasicSecondaryDoesNotSatisfyIntermediate()
    {
        var ad = Ad();
        ad.RequiredEducationLevel = RequiredEducationLevel.Intermediate;
        var seeker = Seeker();
        seeker.EducationLevel = EducationLevel.Basic;
        seeker.BasicEducationStage = BasicEducationStage.Secondary;
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker));
    }

    [Fact]
    public void Education_BasicStageRanksOnTheSameLadder()
    {
        var ad = Ad();
        ad.RequiredEducationLevel = RequiredEducationLevel.Preparatory;
        var seeker = Seeker();
        seeker.EducationLevel = EducationLevel.Basic;

        seeker.BasicEducationStage = BasicEducationStage.Secondary;
        Assert.Equal(2, Calc(ad, seeker).Matched);

        seeker.BasicEducationStage = null; // treated as Primary
        Assert.Equal(1, Calc(ad, seeker).Matched);

        seeker.EducationLevel = null;
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker));
    }

    [Fact]
    public void ComputerSkills_CountedOnlyWhenRequired()
    {
        var ad = Ad();
        var seeker = Seeker();
        seeker.HasComputerSkills = false;
        Assert.Equal(1, Calc(ad, seeker).Total);

        ad.RequiredComputerSkills = true;
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker));

        seeker.HasComputerSkills = true;
        Assert.Equal(new JobMatchResult(2, 2, 100), Calc(ad, seeker));
    }

    [Fact]
    public void YearsOfExperience_ComputedFromExperienceRows_IgnoringProfileFallback()
    {
        var ad = Ad();
        ad.RequiredExperience = ExperienceRange.ThreeToFiveYears;
        var seeker = Seeker();
        seeker.YearsOfExperience = 10; // ignored once experience rows exist

        var twoYears = new[] { Experience(new DateOnly(2020, 1, 1), new DateOnly(2022, 1, 1)) };
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker, experiences: twoYears));

        var fourYears = new[]
        {
            Experience(new DateOnly(2016, 1, 1), new DateOnly(2018, 1, 1)),
            Experience(new DateOnly(2020, 1, 1), new DateOnly(2022, 1, 2)),
        };
        Assert.Equal(new JobMatchResult(2, 2, 100), Calc(ad, seeker, experiences: fourYears));
    }

    [Fact]
    public void YearsOfExperience_NegativeRangeCountsAsZero()
    {
        var ad = Ad();
        ad.RequiredExperience = ExperienceRange.OneToThreeYears;
        var seeker = Seeker();
        var reversed = new[] { Experience(new DateOnly(2022, 1, 1), new DateOnly(2010, 1, 1)) };
        Assert.Equal(1, Calc(ad, seeker, experiences: reversed).Matched);
    }

    [Fact]
    public void YearsOfExperience_FallsBackToProfileWhenNoExperienceRows()
    {
        var ad = Ad();
        ad.RequiredExperience = ExperienceRange.ThreeToFiveYears;
        var seeker = Seeker();

        seeker.YearsOfExperience = 5;
        Assert.Equal(2, Calc(ad, seeker).Matched);

        seeker.YearsOfExperience = 2;
        Assert.Equal(1, Calc(ad, seeker).Matched);

        seeker.YearsOfExperience = null;
        Assert.Equal(1, Calc(ad, seeker).Matched);
    }

    [Fact]
    public void JobLocation_IsDisplayOnly_UnlessNearResidenceIsRequired()
    {
        // 2026-12-03: the job's own governorate no longer counts by itself.
        var ad = Ad();
        ad.Governorate = "القاهرة";
        var seeker = Seeker();
        seeker.Governorate = "الجيزة";
        Assert.Equal(new JobMatchResult(1, 1, 100), Calc(ad, seeker));

        // "شرط قرب السكن" on: the seeker's governorate must match (trimmed)...
        ad.RequireNearResidence = true;
        ad.ResidenceGovernorate = "القاهرة ";
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker));
        seeker.Governorate = " القاهرة";
        Assert.Equal(new JobMatchResult(2, 2, 100), Calc(ad, seeker));

        // ...and the area too, when the ad names one.
        ad.ResidenceArea = "مدينة نصر";
        seeker.City = "المعادي";
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker));
        seeker.City = "مدينة نصر";
        Assert.Equal(new JobMatchResult(2, 2, 100), Calc(ad, seeker));
    }

    [Theory]
    [InlineData(ExperienceRange.LessThanOneYear, 0, false)]
    [InlineData(ExperienceRange.LessThanOneYear, 1, true)]
    [InlineData(ExperienceRange.OneToThreeYears, 7, true)] // minimum: more experience still matches
    [InlineData(ExperienceRange.ThreeToFiveYears, 2, false)]
    [InlineData(ExperienceRange.TenPlusYears, 10, true)]
    public void ExperienceRange_IsAMinimum(ExperienceRange range, int seekerYears, bool matches)
    {
        var ad = Ad();
        ad.RequiredExperience = range;
        var seeker = Seeker();
        seeker.YearsOfExperience = (byte)seekerYears;
        Assert.Equal(matches ? 2 : 1, Calc(ad, seeker).Matched);
        Assert.Equal(2, Calc(ad, seeker).Total);
    }

    [Fact]
    public void NoExperience_IsNotARequirement()
    {
        var ad = Ad();
        ad.RequiredExperience = ExperienceRange.NoExperience;
        Assert.Equal(1, Calc(ad, Seeker()).Total);
    }

    [Fact]
    public void Age_FromDateOfBirth_InclusiveRange_MissingBirthDateNotMatched()
    {
        var today = new DateOnly(2026, 12, 3);
        var ad = Ad();
        ad.RequiredAgeMin = 20;
        ad.RequiredAgeMax = 30;
        var seeker = Seeker();

        Assert.Equal(1, JobMatchCalculator.Calculate(ad, [], seeker, [], [], today).Matched); // no DOB

        seeker.DateOfBirth = new DateOnly(1996, 12, 3); // turns 30 today
        Assert.Equal(2, JobMatchCalculator.Calculate(ad, [], seeker, [], [], today).Matched);
        seeker.DateOfBirth = new DateOnly(1995, 12, 3); // turns 31 today
        Assert.Equal(1, JobMatchCalculator.Calculate(ad, [], seeker, [], [], today).Matched);
        seeker.DateOfBirth = new DateOnly(2006, 12, 4); // 19, turns 20 tomorrow
        Assert.Equal(1, JobMatchCalculator.Calculate(ad, [], seeker, [], [], today).Matched);
        seeker.DateOfBirth = new DateOnly(2006, 12, 3); // turns 20 today
        Assert.Equal(2, JobMatchCalculator.Calculate(ad, [], seeker, [], [], today).Matched);
    }

    [Fact]
    public void Gender_AndSocialStatus_CountOnlyWhenSet()
    {
        var ad = Ad();
        var seeker = Seeker();
        seeker.Gender = Gender.Female;
        seeker.SocialStatus = SocialStatus.Single;
        Assert.Equal(1, Calc(ad, seeker).Total); // "الاتنين" / any status = not counted

        ad.RequiredGender = Gender.Male;
        ad.RequiredSocialStatus = SocialStatus.Single;
        Assert.Equal(new JobMatchResult(2, 3, 67), Calc(ad, seeker));

        seeker.Gender = Gender.Male;
        Assert.Equal(new JobMatchResult(3, 3, 100), Calc(ad, seeker));
    }

    [Fact]
    public void Conscription_CountedForMale()
    {
        var ad = Ad();
        ad.RequiredConscription = ConscriptionRequirement.CompletedOnly;
        var seeker = Seeker();
        seeker.Gender = Gender.Male;

        seeker.ConscriptionStatus = ConscriptionStatus.Completed;
        Assert.Equal(new JobMatchResult(2, 2, 100), Calc(ad, seeker));

        seeker.ConscriptionStatus = ConscriptionStatus.Exempted;
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker));

        seeker.ConscriptionStatus = null;
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker));
    }

    [Fact]
    public void Conscription_CompletedOrExempted_AcceptsBothButNotDeferred()
    {
        var ad = Ad();
        ad.RequiredConscription = ConscriptionRequirement.CompletedOrExempted;
        var seeker = Seeker();
        seeker.Gender = Gender.Male;

        seeker.ConscriptionStatus = ConscriptionStatus.Exempted;
        Assert.Equal(2, Calc(ad, seeker).Matched);

        seeker.ConscriptionStatus = ConscriptionStatus.Completed;
        Assert.Equal(2, Calc(ad, seeker).Matched);

        seeker.ConscriptionStatus = ConscriptionStatus.Deferred;
        Assert.Equal(1, Calc(ad, seeker).Matched);
    }

    [Fact]
    public void Conscription_NeverCountedForFemale()
    {
        var ad = Ad();
        ad.RequiredConscription = ConscriptionRequirement.CompletedOnly;
        var seeker = Seeker();
        seeker.Gender = Gender.Female;
        seeker.ConscriptionStatus = ConscriptionStatus.Deferred;
        Assert.Equal(new JobMatchResult(1, 1, 100), Calc(ad, seeker));
    }

    [Fact]
    public void Conscription_NullGender_CountedOnlyWhenStatusIsSet()
    {
        var ad = Ad();
        ad.RequiredConscription = ConscriptionRequirement.CompletedOnly;
        var seeker = Seeker();
        seeker.Gender = null;

        seeker.ConscriptionStatus = null;
        Assert.Equal(new JobMatchResult(1, 1, 100), Calc(ad, seeker));

        seeker.ConscriptionStatus = ConscriptionStatus.Deferred;
        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker));
    }

    [Fact]
    public void Languages_EachRequirementIsItsOwnCondition_UsingTheAverageOfFourSkills()
    {
        var ad = Ad();
        var requirements = new[]
        {
            Requirement(LanguageCode.English, LanguageProficiencyLevel.Good), // 2
            Requirement(LanguageCode.French, LanguageProficiencyLevel.Fair),  // 1
        };
        var seeker = Seeker();
        var languages = new[]
        {
            // (4 + 3 + 1 + 0) / 4 = 2.0 >= Good
            Language(LanguageCode.English, LanguageProficiencyLevel.Excellent, LanguageProficiencyLevel.VeryGood, LanguageProficiencyLevel.Fair, LanguageProficiencyLevel.Weak),
            // (1 + 0 + 0 + 0) / 4 = 0.25 < Fair
            Language(LanguageCode.French, LanguageProficiencyLevel.Fair, LanguageProficiencyLevel.Weak, LanguageProficiencyLevel.Weak, LanguageProficiencyLevel.Weak),
        };

        Assert.Equal(new JobMatchResult(2, 3, 67), Calc(ad, seeker, requirements, languages));
    }

    [Fact]
    public void Languages_AverageJustBelowMinimum_DoesNotMatch()
    {
        var ad = Ad();
        var requirements = new[] { Requirement(LanguageCode.English, LanguageProficiencyLevel.Good) };
        var seeker = Seeker();
        // (2 + 2 + 2 + 1) / 4 = 1.75 < 2
        var languages = new[] { Language(LanguageCode.English, LanguageProficiencyLevel.Good, LanguageProficiencyLevel.Good, LanguageProficiencyLevel.Good, LanguageProficiencyLevel.Fair) };

        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker, requirements, languages));
    }

    [Fact]
    public void Languages_MissingLanguageOrOtherDoesNotMatch()
    {
        var ad = Ad();
        var requirements = new[] { Requirement(LanguageCode.German, LanguageProficiencyLevel.Weak) };
        var seeker = Seeker();
        var languages = new[]
        {
            Language(LanguageCode.Other, LanguageProficiencyLevel.Excellent, LanguageProficiencyLevel.Excellent, LanguageProficiencyLevel.Excellent, LanguageProficiencyLevel.Excellent),
            Language(LanguageCode.English, LanguageProficiencyLevel.Excellent, LanguageProficiencyLevel.Excellent, LanguageProficiencyLevel.Excellent, LanguageProficiencyLevel.Excellent),
        };

        Assert.Equal(new JobMatchResult(1, 2, 50), Calc(ad, seeker, requirements, languages));
    }

    [Fact]
    public void Percent_IsRoundedToNearestInteger()
    {
        var ad = Ad();
        ad.RequiredComputerSkills = true;
        ad.RequiredJobTitle = "طباخ";
        var seeker = Seeker();
        seeker.DesiredCategoryId = Guid.NewGuid();
        seeker.HasComputerSkills = true;

        Assert.Equal(new JobMatchResult(1, 3, 33), Calc(ad, seeker)); // 33.33

        seeker.JobTitle = "طباخ";
        Assert.Equal(new JobMatchResult(2, 3, 67), Calc(ad, seeker)); // 66.67
    }

    [Fact]
    public void EverySpecifiedCondition_IsCounted()
    {
        var ad = Ad();
        ad.RequiredJobTitle = "طباخ";
        ad.RequiredCareerLevel = CareerLevel.Experienced;
        ad.RequiredDetailedCareerLevel = DetailedCareerLevel.Junior;
        ad.RequiredEducationLevel = RequiredEducationLevel.Secondary;
        ad.RequiredComputerSkills = true;
        ad.RequiredExperience = ExperienceRange.OneToThreeYears;
        ad.RequireNearResidence = true;
        ad.ResidenceGovernorate = "القاهرة";
        ad.RequiredConscription = ConscriptionRequirement.CompletedOrExempted;
        var requirements = new[]
        {
            Requirement(LanguageCode.Arabic, LanguageProficiencyLevel.Excellent),
            Requirement(LanguageCode.English, LanguageProficiencyLevel.Weak),
        };
        var seeker = Seeker();
        seeker.JobTitle = "طباخ";
        seeker.CareerLevel = CareerLevel.Experienced;
        seeker.DetailedCareerLevel = DetailedCareerLevel.Junior;
        seeker.EducationLevel = EducationLevel.Intermediate;
        seeker.HasComputerSkills = true;
        seeker.YearsOfExperience = 1;
        seeker.Governorate = "القاهرة";
        seeker.Gender = Gender.Male;
        seeker.ConscriptionStatus = ConscriptionStatus.Exempted;
        var languages = new[]
        {
            Language(LanguageCode.Arabic, LanguageProficiencyLevel.Excellent, LanguageProficiencyLevel.Excellent, LanguageProficiencyLevel.Excellent, LanguageProficiencyLevel.Excellent),
            Language(LanguageCode.English, LanguageProficiencyLevel.Weak, LanguageProficiencyLevel.Weak, LanguageProficiencyLevel.Weak, LanguageProficiencyLevel.Weak),
        };

        Assert.Equal(new JobMatchResult(11, 11, 100), Calc(ad, seeker, requirements, languages));
    }

    [Fact]
    public void NotificationThreshold_Is70()
    {
        Assert.Equal(70, JobMatchCalculator.NotificationThresholdPercent);
    }
}
