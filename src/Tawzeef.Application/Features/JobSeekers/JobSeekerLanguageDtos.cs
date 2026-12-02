using System.ComponentModel.DataAnnotations;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.JobSeekers;

public class CreateJobSeekerLanguageDto
{
    public LanguageCode LanguageCode { get; set; }

    /// <summary>Required when LanguageCode is Other, ignored otherwise.</summary>
    [MaxLength(100, ErrorMessage = "اسم اللغة طويل أكتر من اللازم.")]
    public string? OtherLanguageName { get; set; }

    public LanguageProficiencyLevel ReadingLevel { get; set; }
    public LanguageProficiencyLevel WritingLevel { get; set; }
    public LanguageProficiencyLevel ListeningLevel { get; set; }
    public LanguageProficiencyLevel SpeakingLevel { get; set; }
}

/// <summary>Full-replace PUT, same convention as every other profile-update DTO in this
/// codebase.</summary>
public class UpdateJobSeekerLanguageDto : CreateJobSeekerLanguageDto;

public class JobSeekerLanguageDto
{
    public Guid Id { get; set; }
    public string LanguageCode { get; set; } = string.Empty;
    public string? OtherLanguageName { get; set; }
    public LanguageProficiencyLevel ReadingLevel { get; set; }
    public LanguageProficiencyLevel WritingLevel { get; set; }
    public LanguageProficiencyLevel ListeningLevel { get; set; }
    public LanguageProficiencyLevel SpeakingLevel { get; set; }
}
