using Tawzeef.Domain.Common;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Entities.JobAdvertisements;

/// <summary>DATABASE_DOCUMENTATION.md §5, WORKFLOWS_AND_STATE_MACHINES.md §5. City is still free
/// text (DATABASE_DOCUMENTATION.md §7.1's City lookup table is a proposed, not-yet-confirmed
/// addition) — same deviation as Employer.City/JobSeekerProfile.City. Category is split in two,
/// confirmed 2026-11-23: <see cref="Category"/> stays free text — now specifically the employer's
/// own suggestion, typed at creation, never authoritative — and <see cref="CategoryId"/> is the
/// office-assigned real category (<see cref="JobCategory"/>), set during review and required
/// before approval. Public search/display use <see cref="CategoryId"/> once set; the employer's
/// free text is for the office's reference only.</summary>
public class JobAdvertisement : IEntity
{
    public Guid Id { get; set; }

    public Guid OfficeId { get; set; }
    public Guid EmployerId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ExperienceRequirement { get; set; }
    public string? WorkingHours { get; set; }
    public string? Address { get; set; }

    /// <summary>The employer's own free-text guess at creation time — never authoritative, never
    /// used for search/display once <see cref="CategoryId"/> is assigned. See the class doc comment.</summary>
    public string? Category { get; set; }

    /// <summary>Confirmed 2026-11-30: which real <see cref="JobCategory"/> the employer picked from
    /// a search/autocomplete when what they typed matched one exactly — reference only, for the
    /// office's review screen to pre-fill and confirm in one click. Never applied to
    /// <see cref="CategoryId"/> automatically; the office still always makes the real assignment
    /// (JobAdvertisementReviewService.AssignCategoryAsync). Null when the employer's text didn't
    /// match anything (a genuinely new category suggestion — <see cref="Category"/> carries that case).</summary>
    public Guid? SuggestedCategoryId { get; set; }

    /// <summary>Office-assigned, set during review (JobAdvertisementReviewService.AssignCategoryAsync)
    /// — required before <see cref="JobAdvertisementStatus.UnderReview"/> can move to Approved.</summary>
    public Guid? CategoryId { get; set; }

    /// <summary>Added 2026-12-02 alongside Platform.City (the real city/markaz lookup) — City below
    /// now cascades on this instead of duplicating the governorate list itself. Plain text by
    /// name, same convention as City/Category elsewhere, not a FK.</summary>
    public string? Governorate { get; set; }
    public string? City { get; set; }
    public EmploymentType? EmploymentType { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public int VacancyCount { get; set; } = 1;

    // ---- Requirement fields added 2026-12-02, mirroring the same enums just added to
    // JobSeekerProfile (خطوات التسجيل لطالب العمل.docx) — informational only, shown to a job
    // seeker browsing the ad; never enforced against their own profile (no application is
    // blocked for not meeting these, same as the pre-existing free-text ExperienceRequirement).
    // Deliberately no equivalent of JobSeekerProfile's SocialStatus/ConscriptionStatus here —
    // confirmed 2026-12-02: those are personal-status fields, not appropriate as a job
    // requirement.
    public CareerLevel? RequiredCareerLevel { get; set; }
    public DetailedCareerLevel? RequiredDetailedCareerLevel { get; set; }
    public bool RequiredComputerSkills { get; set; }

    public JobAdvertisementStatus Status { get; set; } = JobAdvertisementStatus.Draft;
    public DateTime? SubmittedAt { get; set; }
    public Guid? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime? PublishedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    /// <summary>Last time the employer was reminded about applicants still NotYetContacted on this
    /// ad — null means never. Only reset by a new reminder tick, never cleared; the reminder simply
    /// stops firing once no NotYetContacted applicant remains or the ad leaves Published.</summary>
    public DateTime? PendingApplicantsLastNotifiedAt { get; set; }

    /// <summary>Set once, a few days before ExpiresAt, so the employer gets one "renew before it
    /// expires" nudge — never repeated, unlike PendingApplicantsLastNotifiedAt above.</summary>
    public DateTime? ExpiryReminderSentAt { get; set; }

    /// <summary>Set only on a renewal's new row — WORKFLOWS_AND_STATE_MACHINES.md §5 confirmed
    /// item 17: renewal always creates a new advertisement, never an extension of the old one.</summary>
    public Guid? RenewedFromAdvertisementId { get; set; }

    /// <summary>Which office package this ad's payment was confirmed against — reference only, for
    /// display/reporting (JobAdvertisementPackage's doc comment on why CvViewLimit below is a
    /// snapshot, not a live lookup through this id).</summary>
    public Guid? JobAdvertisementPackageId { get; set; }

    /// <summary>Snapshotted from the chosen package at ConfirmPaymentAsync — null means unlimited.
    /// A package's own CvViewLimit can change later without affecting an already-paid ad.</summary>
    public int? CvViewLimit { get; set; }

    /// <summary>How many distinct applicants have had their CV unlocked so far — see
    /// ApplicantReviewService.GetCvAsync and JobApplication.CvViewedAt.</summary>
    public int CvViewsUsed { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
