using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.CommercialAds;

/// <summary>peppy-greeting-lighthouse.md's plan §2 — each office defines its own commercial-ad
/// pricing tiers, mirroring JobAdvertisements.JobAdvertisementPackage exactly. Seeded with 3
/// defaults on office creation (OfficeService.CreateAsync), then fully editable by the office. A
/// CommercialAd snapshots the chosen package's Price/Currency/DurationDays/Level onto itself at
/// payment time rather than referencing this row live — editing or deactivating a package later
/// never changes what an already-paid ad already bought or where it shows
/// (Common.CommercialAdPlacementRules).</summary>
public class CommercialAdPackage : IEntity
{
    public Guid Id { get; set; }

    public Guid OfficeId { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>1/2/3 — also decides which placements this package unlocks, cumulatively
    /// (Common.CommercialAdPlacementRules.LevelCoversPlacement). Not a hard-coded cap on how many
    /// packages an office may have, just the expected typical count.</summary>
    public int Level { get; set; }

    public decimal Price { get; set; }
    public string Currency { get; set; } = "EGP";

    public int DurationDays { get; set; }

    /// <summary>Lets an office retire a tier without deleting it — past ads that bought it keep
    /// their own snapshotted values regardless, this only hides it from new purchases.</summary>
    public bool IsActive { get; set; } = true;

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
}
