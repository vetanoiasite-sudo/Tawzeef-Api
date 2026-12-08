using Tawzeef.Domain.Common;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Entities.CommercialAds;

/// <summary>peppy-greeting-lighthouse.md's plan §3 — a paid commercial banner ad bought by an
/// Advertisers.Advertiser through a specific office, mirroring JobAdvertisements.JobAdvertisement's
/// review/payment lifecycle but trimmed to just an image creative (no category/salary/experience
/// fields — those only make sense for a job posting).</summary>
public class CommercialAd : IEntity
{
    public Guid Id { get; set; }

    public Guid OfficeId { get; set; }
    public Guid AdvertiserId { get; set; }

    public string Title { get; set; } = string.Empty;

    /// <summary>The ad creative — unlike every other private upload in this app, this is meant to
    /// be publicly visible once Published, served through an [AllowAnonymous] endpoint (same
    /// convention as Employer.LogoStorageKey / OfficeBanner.ImageStorageKey).</summary>
    public string ImageStorageKey { get; set; } = string.Empty;
    public string ImageOriginalFileName { get; set; } = string.Empty;
    public string ImageContentType { get; set; } = string.Empty;

    /// <summary>Optional — where a click on the ad should go. Null means the ad is just a visual,
    /// not clickable.</summary>
    public string? ClickThroughUrl { get; set; }

    public CommercialAdStatus Status { get; set; } = CommercialAdStatus.Draft;
    public DateTime? SubmittedAt { get; set; }
    public Guid? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime? PublishedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Set when the office closes the ad after a refund (CommercialAdStatus.Closed).</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Confirmed 2026-11-30: the advertiser picks this at creation time (CreateCommercialAdDto),
    /// not the office at payment-confirm time — reversed from the job-ad-packages flow per explicit
    /// product decision. Still just a reference for display/reporting (CommercialAdPackage's doc
    /// comment on why PlacementLevel below is a snapshot, not a live lookup through this id) — it
    /// can be re-picked via UpdateCommercialAdDto while still Draft/Rejected.</summary>
    public Guid? CommercialAdPackageId { get; set; }

    /// <summary>Snapshotted from the chosen package's Level at payment time — decides where this ad
    /// shows (Common.CommercialAdPlacementRules.LevelCoversPlacement), immune to the package being
    /// edited or deactivated afterward. Null until paid/published.</summary>
    public int? PlacementLevel { get; set; }

    /// <summary>Confirmed 2026-12-03 (product owner): the package terms as they were when the
    /// advertiser picked the package (same rule as JobAdvertisement.PackagePrice) — payment, the
    /// published duration and the placement level use these, never the package's live values.</summary>
    public decimal? PackagePrice { get; set; }
    public string? PackageCurrency { get; set; }
    public int? PackageDurationDays { get; set; }
    public int? PackageLevel { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
