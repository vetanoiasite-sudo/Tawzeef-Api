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
        IReadOnlyCollection<JobSeekerExperience> seekerExperiences)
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

        if (ad.RequiredMinYearsOfExperience is { } requiredYears && requiredYears > 0)
            Count(YearsOfExperience(seeker, seekerExperiences) >= requiredYears);

        if (!string.IsNullOrWhiteSpace(ad.Governorate))
            Count(string.Equals(seeker.Governorate?.Trim(), ad.Governorate.Trim(), StringComparison.Ordinal));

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

    private static double YearsOfExperience(JobSeekerProfile seeker, IReadOnlyCollection<JobSeekerExperience> experiences) =>
        experiences.Count > 0
            ? experiences.Sum(e => Math.Max(0, e.EndDate.DayNumber - e.StartDate.DayNumber)) / 365.25
            : seeker.YearsOfExperience ?? 0;

    private static bool ConscriptionApplies(JobSeekerProfile seeker) =>
        seeker.Gender == Gender.Male || (seeker.Gender == null && seeker.ConscriptionStatus != null);

    private static double AverageLevel(JobSeekerLanguage l) =>
        ((int)l.ReadingLevel + (int)l.WritingLevel + (int)l.ListeningLevel + (int)l.SpeakingLevel) / 4.0;
}
