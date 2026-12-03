using Tawzeef.Domain.Common;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Entities.Employers;

/// <summary>DATABASE_DOCUMENTATION.md §5. Created as a Draft stub at registration; fields beyond
/// LegalName/DisplayName/RepresentativeName are filled in by the "complete company profile" step
/// (not built yet) — same deferral as JobSeekerProfile.</summary>
public class Employer : IEntity
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string LegalName { get; set; } = string.Empty;
    /// <summary>Shown publicly on job listings — never contact info (BUSINESS_REQUIREMENTS.md §6.2).</summary>
    public string DisplayName { get; set; } = string.Empty;
    public string? BusinessActivity { get; set; }
    public string? Address { get; set; }

    /// <summary>Added 2026-12-02 alongside Platform.City — City below now cascades on this instead
    /// of duplicating the governorate list itself.</summary>
    public string? Governorate { get; set; }
    public string? City { get; set; }
    /// <summary>Private — never serialized into a public job DTO.</summary>
    public string? CompanyEmail { get; set; }
    /// <summary>Private — same.</summary>
    public string? CompanyPhone { get; set; }
    public string? RepresentativeName { get; set; }
    public string? RepresentativeRole { get; set; }

    /// <summary>Confirmed 2026-12-03 (product owner): decides the extra required documents —
    /// Pharmacy adds the pharmacy licence, Shop adds the lease contract + shop licence, Other
    /// (company, factory, anything else) needs only the base 3. Existing employers default to Other.</summary>
    public EmployerBusinessType BusinessType { get; set; } = EmployerBusinessType.Other;

    /// <summary>Optional website or social page link (2026-12-03). Private, like the contact info.</summary>
    public string? Website { get; set; }

    /// <summary>The recruitment officer (2026-12-03) — separate from the company representative.
    /// Name + phone are required from the employer (registration and their own profile edits);
    /// email is optional. Null on employers registered before this existed. Private: never public.</summary>
    public string? HiringContactName { get; set; }
    public string? HiringContactPhone { get; set; }
    public string? HiringContactEmail { get; set; }

    /// <summary>Company logo — unlike every other upload in this app, this is meant to be
    /// publicly visible on job listings, so it's served through an [AllowAnonymous] endpoint
    /// instead of the authenticated-only document download pattern. No review workflow: a new
    /// upload just replaces the previous one.</summary>
    public string? LogoStorageKey { get; set; }
    public string? LogoOriginalFileName { get; set; }
    public string? LogoContentType { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
