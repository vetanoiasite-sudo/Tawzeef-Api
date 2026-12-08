using Tawzeef.Domain.Common;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Entities.JobSeekers;

/// <summary>DATABASE_DOCUMENTATION.md §4. Created as a Draft stub at registration; fields beyond
/// FullName/MobileNumber are filled in by the "complete profile" step (not built yet).</summary>
public class JobSeekerProfile : IEntity
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }

    /// <summary>Added 2026-12-02 alongside the real City lookup table below — previously the only
    /// geographic field was (confusingly) a "City" picker that actually listed governorates. Plain
    /// text, by name, same convention as City/Category elsewhere (Governorate's own doc comment) —
    /// not a FK, since nothing queries by it.</summary>
    public string? Governorate { get; set; }

    /// <summary>Confirmed 2026-12-02: now sourced from the real Cities lookup table (cascading on
    /// the chosen Governorate above), not a second copy of the governorate list.</summary>
    public string? City { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Education { get; set; }
    public byte? YearsOfExperience { get; set; }
    public string? Skills { get; set; }
    public string? CareerSummary { get; set; }
    public string? JobTitle { get; set; }

    /// <summary>The job seeker's own single preferred JobCategory — same lookup table a
    /// JobAdvertisement is assigned to. Drives the "new ad in your field" notification on publish.</summary>
    public Guid? DesiredCategoryId { get; set; }

    // ---- Registration-spec fields added 2026-12-02 (خطوات التسجيل لطالب العمل.docx) ----

    /// <summary>Confirmed 2026-12-02: drives whether the conscription fields apply at all.</summary>
    public Gender? Gender { get; set; }

    public SocialStatus? SocialStatus { get; set; }

    public ConscriptionStatus? ConscriptionStatus { get; set; }

    /// <summary>Only meaningful when <see cref="ConscriptionStatus"/> is Completed.</summary>
    public ConscriptionServiceRating? ConscriptionServiceRating { get; set; }

    /// <summary>Only meaningful when <see cref="ConscriptionStatus"/> is Exempted — free text, no
    /// fixed list of exemption reasons was specified.</summary>
    public string? ConscriptionExemptionReason { get; set; }

    public bool HasComputerSkills { get; set; }

    /// <summary>Only meaningful when <see cref="HasComputerSkills"/> is true.</summary>
    public string? ComputerSkillsDetail { get; set; }

    public CareerLevel? CareerLevel { get; set; }

    public DetailedCareerLevel? DetailedCareerLevel { get; set; }

    // ---- Education fields added 2026-12-02 — the new primary way education is captured; the
    // older free-text Education property above stays untouched, not removed, not migrated. ----

    public EducationLevel? EducationLevel { get; set; }

    /// <summary>Only meaningful when <see cref="EducationLevel"/> is Basic.</summary>
    public BasicEducationStage? BasicEducationStage { get; set; }

    /// <summary>Only meaningful when <see cref="EducationLevel"/> is Intermediate.</summary>
    public IntermediateEducationTrack? IntermediateEducationTrack { get; set; }

    /// <summary>Only meaningful when <see cref="EducationLevel"/> is PostIntermediate.</summary>
    public PostIntermediateType? PostIntermediateType { get; set; }

    /// <summary>Manual text — diploma type name, or institute/college place name. Only meaningful
    /// when <see cref="EducationLevel"/> is PostIntermediate.</summary>
    public string? PostIntermediateDetail { get; set; }

    /// <summary>Only meaningful when <see cref="EducationLevel"/> is Higher or Postgraduate.</summary>
    public string? FacultyName { get; set; }

    public string? Specialization { get; set; }
    public string? University { get; set; }
    public short? GraduationYear { get; set; }

    /// <summary>Optional profile photo — never required, no office review workflow attached
    /// (unlike JobSeekerDocument). Opaque storage key from IFileStorage, same as a document's
    /// SecureFileReference (BUSINESS_REQUIREMENTS.md §17.3) — never a public URL. Visible only to
    /// the job seeker themselves and office staff reviewing the profile; never exposed to an
    /// employer.</summary>
    public string? PhotoStorageKey { get; set; }
    public string? PhotoOriginalFileName { get; set; }
    public string? PhotoContentType { get; set; }

    /// <summary>Set when office data entry registered this job seeker on their behalf (confirmed
    /// 2026-12-08: workers who can't create an account themselves). Any data-entry staff of that
    /// office manages them; their notifications go to the office's data-entry staff; they sign in
    /// with their national ID. Null for a self-registered job seeker.</summary>
    public Guid? EnteredByOfficeId { get; set; }

    /// <summary>The staff member who registered them (DataEntryActivity keeps every later edit).</summary>
    public Guid? EnteredByUserId { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
