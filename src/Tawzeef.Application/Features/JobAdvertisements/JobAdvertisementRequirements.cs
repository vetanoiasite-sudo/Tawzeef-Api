using Tawzeef.Domain.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.Platform;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.JobAdvertisements;

/// <summary>Confirmed 2026-12-02: the one place job-ad category + requirement rules live, shared by
/// the employer's create/update and the office's edit/category assignment so they can't drift.</summary>
internal static class JobAdvertisementRequirements
{
    public const int MaxLanguages = 10;

    public sealed record ValidatedRequirements(
        JobCategory Category,
        string? RequiredJobTitle,
        List<JobAdvertisementLanguageRequirementInputDto> Languages);

    public static async Task<(JobCategory? Category, string? RequiredJobTitle, string? Error)> ValidateCategoryAndTitleAsync(
        IUnitOfWork uow, Guid? categoryId, string? requiredJobTitle, CancellationToken ct)
    {
        if (!categoryId.HasValue || categoryId.Value == Guid.Empty) return (null, null, "لازم تختار التخصص.");

        var category = await uow.Repository<JobCategory>().FindAsync(c => c.Id == categoryId.Value && c.IsActive, ct: ct);
        if (category is null) return (null, null, "التخصص ده مش موجود.");

        var title = requiredJobTitle?.Trim();
        if (string.IsNullOrEmpty(title)) return (category, null, null);

        var option = await uow.Repository<JobTitleOption>().FindAsync(
            o => o.CategoryId == category.Id && o.Name == title && o.IsActive, ct: ct);
        return option is null
            ? (null, null, "المسمى الوظيفي ده مش من مسميات التخصص المختار.")
            : (category, option.Name, null);
    }

    public static async Task<(ValidatedRequirements? Requirements, string? Error)> ValidateAsync(
        IUnitOfWork uow, CreateJobAdvertisementDto dto, CancellationToken ct)
    {
        var (category, title, error) = await ValidateCategoryAndTitleAsync(uow, dto.CategoryId, dto.RequiredJobTitle, ct);
        if (error is not null) return (null, error);

        var languages = dto.RequiredLanguages ?? [];
        if (languages.Count > MaxLanguages) return (null, "عدد اللغات المطلوبة أكتر من اللازم.");
        if (languages.Any(l => !Enum.IsDefined(l.LanguageCode) || !Enum.IsDefined(l.MinLevel)))
            return (null, "اللغة المطلوبة أو مستواها مش صحيح.");
        if (languages.Any(l => l.LanguageCode == LanguageCode.Other))
            return (null, "اختار لغة من القائمة — \"لغة أخرى\" مش متاحة كشرط في الإعلان.");
        if (languages.Select(l => l.LanguageCode).Distinct().Count() != languages.Count)
            return (null, "متكررش نفس اللغة أكتر من مرة.");

        var termsError = await JobAdvertisementTerms.ValidateAsync(uow, dto.Terms, ct);
        if (termsError is not null) return (null, termsError);

        return (new ValidatedRequirements(category!, title, languages), null);
    }

    public static bool IsEngineering(JobCategory category) => category.Name == JobCategorySeed.EngineeringCategoryName;

    /// <summary>Sets CategoryId and every Required* field, then replaces the ad's language rows.</summary>
    public static async Task ApplyAsync(
        IUnitOfWork uow, JobAdvertisement ad, CreateJobAdvertisementDto dto, ValidatedRequirements validated, CancellationToken ct)
    {
        ad.CategoryId = validated.Category.Id;
        ad.RequiredJobTitle = validated.RequiredJobTitle;
        ad.RequiredCareerLevel = dto.RequiredCareerLevel == CareerLevel.Unspecified ? null : dto.RequiredCareerLevel;
        ad.RequiredDetailedCareerLevel = IsEngineering(validated.Category) ? dto.RequiredDetailedCareerLevel : null;
        ad.RequiredComputerSkills = dto.RequiredComputerSkills;
        ad.RequiredEducationLevel = dto.RequiredEducationLevel;
        ad.RequiredConscription = dto.RequiredConscription;

        // After RequiredComputerSkills is set — the computer note is kept only when it's required.
        JobAdvertisementTerms.Apply(ad, dto.Terms);

        await ReplaceLanguagesAsync(uow, ad.Id,
            validated.Languages.Select(l => new JobAdvertisementLanguageRequirement
            {
                Id = Guid.NewGuid(),
                JobAdvertisementId = ad.Id,
                LanguageCode = l.LanguageCode,
                MinLevel = l.MinLevel,
            }).ToList(), ct);
    }

    public static async Task ReplaceLanguagesAsync(
        IUnitOfWork uow, Guid jobAdvertisementId, IReadOnlyCollection<JobAdvertisementLanguageRequirement> languages, CancellationToken ct)
    {
        var repository = uow.Repository<JobAdvertisementLanguageRequirement>();
        foreach (var existing in await repository.ListAsync(l => l.JobAdvertisementId == jobAdvertisementId, ct: ct))
            repository.Delete(existing);
        if (languages.Count > 0) await repository.AddRangeAsync(languages, ct);
    }

    public static Task<IReadOnlyList<JobAdvertisementLanguageRequirement>> LoadLanguagesAsync(
        IUnitOfWork uow, Guid jobAdvertisementId, CancellationToken ct) =>
        uow.Repository<JobAdvertisementLanguageRequirement>().ListAsync(l => l.JobAdvertisementId == jobAdvertisementId, ct: ct);

    public static async Task<Dictionary<Guid, List<JobAdvertisementLanguageRequirement>>> LoadLanguagesByAdAsync(
        IUnitOfWork uow, IReadOnlyCollection<Guid> jobAdvertisementIds, CancellationToken ct)
    {
        if (jobAdvertisementIds.Count == 0) return [];
        var rows = await uow.Repository<JobAdvertisementLanguageRequirement>().ListAsync(
            l => jobAdvertisementIds.Contains(l.JobAdvertisementId), ct: ct);
        return rows.GroupBy(l => l.JobAdvertisementId).ToDictionary(g => g.Key, g => g.ToList());
    }

    public static List<JobAdvertisementLanguageRequirementDto> ToDtos(IEnumerable<JobAdvertisementLanguageRequirement>? languages) =>
        languages is null
            ? []
            : languages.OrderBy(l => l.LanguageCode)
                .Select(l => new JobAdvertisementLanguageRequirementDto { LanguageCode = l.LanguageCode.ToString(), MinLevel = l.MinLevel.ToString() })
                .ToList();
}
