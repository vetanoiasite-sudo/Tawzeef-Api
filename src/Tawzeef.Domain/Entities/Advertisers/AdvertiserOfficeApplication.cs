using Tawzeef.Domain.Common;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Entities.Advertisers;

/// <summary>peppy-greeting-lighthouse.md's plan — mirrors Employers.EmployerOfficeApplication but
/// without CooperationStatus/suspend (out of scope: the plan only asked for per-office ad
/// packages, not an advertiser-vetting workflow). An advertiser may work with several offices (or
/// all of them); CommercialAdService.CreateAsync requires an Approved row here for the chosen
/// office before a draft ad can even be started. Registration auto-approves every row it creates
/// (AuthService.RegisterAdvertiserAsync) — no document/KYC review step exists for this account
/// type, unlike Employer/JobSeeker — so VerificationStatus/ApprovedBy/ApprovedAt/RejectionReason
/// exist for a future office-side vetting step but are not yet exercised by any review queue.</summary>
public class AdvertiserOfficeApplication : IEntity
{
    public Guid Id { get; set; }

    public Guid AdvertiserId { get; set; }
    public Guid OfficeId { get; set; }

    public AdvertiserVerificationStatus VerificationStatus { get; set; } = AdvertiserVerificationStatus.Draft;
    public Guid? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
