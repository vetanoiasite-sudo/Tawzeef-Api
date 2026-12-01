using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.Advertisers;

/// <summary>peppy-greeting-lighthouse.md's plan — a brand-new account type (confirmed 2026-11-30:
/// a commercial-ad buyer is never an Employer), simpler than <see cref="Employers.Employer"/>: no
/// legal/business-activity fields, just an identity plus an optional logo.</summary>
public class Advertiser : IEntity
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    /// <summary>Shown on the ad's management screens — not on the public ad itself (the ad's own
    /// image is what the public sees).</summary>
    public string DisplayName { get; set; } = string.Empty;
    public string? RepresentativeName { get; set; }
    /// <summary>Private — never serialized into a public DTO.</summary>
    public string? CompanyPhone { get; set; }
    /// <summary>Private — same.</summary>
    public string? CompanyEmail { get; set; }

    public string? LogoStorageKey { get; set; }
    public string? LogoOriginalFileName { get; set; }
    public string? LogoContentType { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
