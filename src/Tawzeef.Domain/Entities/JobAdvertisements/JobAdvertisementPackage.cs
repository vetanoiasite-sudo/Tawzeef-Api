using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.JobAdvertisements;

/// <summary>peppy-greeting-lighthouse.md's plan — each office defines its own pricing tiers for a
/// job advertisement (price, how many distinct applicant CVs the employer may unlock, and how many
/// days the ad stays published once paid). Seeded with 3 defaults on office creation
/// (OfficeService.CreateAsync), then fully editable by the office. A JobAdvertisement snapshots
/// the chosen package's values onto itself at payment time (JobAdvertisementReviewService.
/// ConfirmPaymentAsync) rather than referencing this row live, so editing or deactivating a package
/// later never changes what an already-paid ad already bought.</summary>
public class JobAdvertisementPackage : IEntity
{
    public Guid Id { get; set; }

    public Guid OfficeId { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>1/2/3 — display order, lowest first. Not a hard-coded cap on how many packages an
    /// office may have, just the expected typical count.</summary>
    public int Level { get; set; }

    public decimal Price { get; set; }
    public string Currency { get; set; } = "EGP";

    /// <summary>Null means unlimited — the employer may unlock every applicant's CV.</summary>
    public int? CvViewLimit { get; set; }

    public int DurationDays { get; set; }

    /// <summary>Lets an office retire a tier without deleting it — past ads that bought it keep
    /// their own snapshotted values regardless, this only hides it from new purchases.</summary>
    public bool IsActive { get; set; } = true;

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
}
