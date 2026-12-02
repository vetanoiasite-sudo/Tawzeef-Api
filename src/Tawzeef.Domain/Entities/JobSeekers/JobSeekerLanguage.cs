using Tawzeef.Domain.Common;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Entities.JobSeekers;

/// <summary>A language the job seeker rates themselves on, one row per language — self-reported,
/// no office review (same convention as JobSeekerCourse). خطوات التسجيل لطالب العمل.docx item 12:
/// each language is rated separately across reading/writing/listening/speaking.</summary>
public class JobSeekerLanguage : IEntity
{
    public Guid Id { get; set; }
    public Guid JobSeekerId { get; set; }

    public string LanguageName { get; set; } = string.Empty;

    public LanguageProficiencyLevel ReadingLevel { get; set; }
    public LanguageProficiencyLevel WritingLevel { get; set; }
    public LanguageProficiencyLevel ListeningLevel { get; set; }
    public LanguageProficiencyLevel SpeakingLevel { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
