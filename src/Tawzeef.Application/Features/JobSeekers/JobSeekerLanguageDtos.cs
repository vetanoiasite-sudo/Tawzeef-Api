using System.ComponentModel.DataAnnotations;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.JobSeekers;

public class CreateJobSeekerLanguageDto
{
    [Required(ErrorMessage = "اسم اللغة مطلوب."), MaxLength(100, ErrorMessage = "اسم اللغة طويل أكتر من اللازم.")]
    public string LanguageName { get; set; } = string.Empty;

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
    public string LanguageName { get; set; } = string.Empty;
    public LanguageProficiencyLevel ReadingLevel { get; set; }
    public LanguageProficiencyLevel WritingLevel { get; set; }
    public LanguageProficiencyLevel ListeningLevel { get; set; }
    public LanguageProficiencyLevel SpeakingLevel { get; set; }
}
