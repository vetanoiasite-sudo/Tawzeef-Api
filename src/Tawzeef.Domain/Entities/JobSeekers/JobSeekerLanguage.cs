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

    /// <summary>Confirmed 2026-12-02: a fixed list (was free text) so job-ad language requirements
    /// can match it.</summary>
    public LanguageCode LanguageCode { get; set; }

    /// <summary>Only set when <see cref="LanguageCode"/> is Other.</summary>
    public string? OtherLanguageName { get; set; }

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
