using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.JobSeekers;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.Matching;

public record JobMatchResult(int Matched, int Total, int Percent);

/// <summary>Confirmed 2026-12-02: the single source of truth for how well a job seeker fits a job
/// ad — used for both public job-list ranking and the "new matching job" notification. Pure, no DB.
/// A condition only counts when the ad specifies it; the category always counts, so Total ≥ 1.
/// Callers pass only active (non-deleted) language/experience rows.</summary>
public static class JobMatchCalculator
{
    public const int NotificationThresholdPercent = 70;

    public static JobMatchResult Calculate(
        JobAdvertisement ad,
        IReadOnlyCollection<JobAdvertisementLanguageRequirement> adLanguages,
        JobSeekerProfile seeker,
        IReadOnlyCollection<JobSeekerLanguage> seekerLanguages,
        IReadOnlyCollection<JobSeekerExperience> seekerExperiences,
        DateOnly? today = null)
    {
        var matched = 0;
        var total = 0;

        void Count(bool isMatch)
        {
            total++;
            if (isMatch) matched++;
        }

        Count(ad.CategoryId != null && ad.CategoryId == seeker.DesiredCategoryId);

        if (!string.IsNullOrWhiteSpace(ad.RequiredJobTitle))
            Count(string.Equals(seeker.JobTitle?.Trim(), ad.RequiredJobTitle.Trim(), StringComparison.Ordinal));

        if (ad.RequiredCareerLevel is { } requiredCareer && requiredCareer != CareerLevel.Unspecified)
            Count(seeker.CareerLevel is { } career && career != CareerLevel.Unspecified && (int)career >= (int)requiredCareer);

        if (ad.RequiredDetailedCareerLevel is { } requiredDetailed)
            Count(seeker.DetailedCareerLevel is { } detailed && (int)detailed >= (int)requiredDetailed);

        if (ad.RequiredEducationLevel is { } requiredEducation)
            Count(EducationRank(seeker) is { } rank && rank >= (int)requiredEducation);

        if (ad.RequiredComputerSkills)
            Count(seeker.HasComputerSkills);

        // 2026-12-03: experience is a range matched as a MINIMUM (7 years matches "1–3");
        // "بدون خبرة" is no requirement at all.
        if (ad.RequiredExperience is { } experience && experience != ExperienceRange.NoExperience)
        {
            var years = YearsOfExperience(seeker, seekerExperiences);
            Count(experience == ExperienceRange.LessThanOneYear ? years > 0 : years >= MinimumYears(experience));
        }

        // 2026-12-03: age range from the date of birth — no date of birth = not matched.
        if (ad.RequiredAgeMin.HasValue || ad.RequiredAgeMax.HasValue)
            Count(AgeOn(seeker.DateOfBirth, today ?? DateOnly.FromDateTime(DateTime.UtcNow)) is { } age
                && (ad.RequiredAgeMin is not { } minAge || age >= minAge)
                && (ad.RequiredAgeMax is not { } maxAge || age <= maxAge));

        if (ad.RequiredGender is { } requiredGender)
            Count(seeker.Gender == requiredGender);

        if (ad.RequiredSocialStatus is { } requiredSocialStatus)
            Count(seeker.SocialStatus == requiredSocialStatus);

        // 2026-12-03: location counts only when "شرط قرب السكن" is on — then the seeker's own
        // governorate (and area, when the ad names one) must match. The job's location is display-only.
        if (ad.RequireNearResidence && !string.IsNullOrWhiteSpace(ad.ResidenceGovernorate))
            Count(SameName(seeker.Governorate, ad.ResidenceGovernorate)
                && (string.IsNullOrWhiteSpace(ad.ResidenceArea) || SameName(seeker.City, ad.ResidenceArea)));

        if (ad.RequiredConscription is { } requiredConscription && ConscriptionApplies(seeker))
            Count(requiredConscription switch
            {
                ConscriptionRequirement.CompletedOnly => seeker.ConscriptionStatus == ConscriptionStatus.Completed,
                ConscriptionRequirement.CompletedOrExempted => seeker.ConscriptionStatus is ConscriptionStatus.Completed or ConscriptionStatus.Exempted,
                _ => false,
            });

        foreach (var requirement in adLanguages)
            Count(seekerLanguages.Any(l =>
                l.LanguageCode != LanguageCode.Other
                && l.LanguageCode == requirement.LanguageCode
                && AverageLevel(l) >= (int)requirement.MinLevel));

        var percent = (int)Math.Round(matched * 100.0 / total);
        return new JobMatchResult(matched, total, percent);
    }

    /// <summary>Flattens EducationLevel + BasicEducationStage onto RequiredEducationLevel's ladder;
    /// null when the seeker hasn't set an education level.</summary>
    private static int? EducationRank(JobSeekerProfile seeker) => seeker.EducationLevel switch
    {
        EducationLevel.Basic => (int)(seeker.BasicEducationStage ?? BasicEducationStage.Primary),
        EducationLevel.Intermediate => (int)RequiredEducationLevel.Intermediate,
        EducationLevel.PostIntermediate => (int)RequiredEducationLevel.PostIntermediate,
        EducationLevel.Higher => (int)RequiredEducationLevel.Higher,
        EducationLevel.Postgraduate => (int)RequiredEducationLevel.Postgraduate,
        _ => null,
    };

    /// <summary>Confirmed 2026-12-03: the badge ("مطابق X%") is shown only when the category
    /// matches AND the ad specifies at least one condition besides the category — otherwise a
    /// requirement-less legacy ad reads "100%" and another category's ad reads "0%", both
    /// meaningless. Ranking still uses the percent either way.</summary>
    public static bool IsDisplayable(JobAdvertisement ad, JobSeekerProfile seeker, JobMatchResult result) =>
        result.Total > 1 && ad.CategoryId != null && ad.CategoryId == seeker.DesiredCategoryId;

    /// <summary>A null EndDate means "still working here" (confirmed 2026-12-03) — counted up to
    /// today.</summary>
    private static double YearsOfExperience(JobSeekerProfile seeker, IReadOnlyCollection<JobSeekerExperience> experiences)
    {
        if (experiences.Count == 0) return seeker.YearsOfExperience ?? 0;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return experiences.Sum(e => Math.Max(0, (e.EndDate ?? today).DayNumber - e.StartDate.DayNumber)) / 365.25;
    }

    private static int MinimumYears(ExperienceRange range) => range switch
    {
        ExperienceRange.OneToThreeYears => 1,
        ExperienceRange.ThreeToFiveYears => 3,
        ExperienceRange.FiveToTenYears => 5,
        ExperienceRange.TenPlusYears => 10,
        _ => 0,
    };

    private static int? AgeOn(DateOnly? birth, DateOnly today)
    {
        if (birth is not { } b) return null;
        var age = today.Year - b.Year;
        if (today < b.AddYears(age)) age--;
        return age;
    }

    private static bool SameName(string? a, string? b) =>
        !string.IsNullOrWhiteSpace(a) && string.Equals(a.Trim(), b?.Trim(), StringComparison.Ordinal);

    private static bool ConscriptionApplies(JobSeekerProfile seeker) =>
        seeker.Gender == Gender.Male || (seeker.Gender == null && seeker.ConscriptionStatus != null);

    private static double AverageLevel(JobSeekerLanguage l) =>
        ((int)l.ReadingLevel + (int)l.WritingLevel + (int)l.ListeningLevel + (int)l.SpeakingLevel) / 4.0;
}
