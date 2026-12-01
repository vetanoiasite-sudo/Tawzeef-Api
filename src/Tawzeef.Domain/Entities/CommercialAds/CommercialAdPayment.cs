using Tawzeef.Domain.Common;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Entities.CommercialAds;

/// <summary>Mirrors JobAdvertisements.AdvertisementPayment exactly, for a CommercialAd instead of
/// a JobAdvertisement. "Manual" only for v1 — no payment gateway exists in this project yet.</summary>
public class CommercialAdPayment : IEntity
{
    public Guid Id { get; set; }

    public Guid OfficeId { get; set; }
    public Guid AdvertiserId { get; set; }
    public Guid CommercialAdId { get; set; }

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EGP";
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    public string PaymentMethod { get; set; } = "Manual";
    public string? TransactionReference { get; set; }

    public DateTime? PaidAt { get; set; }

    public Guid RecordedBy { get; set; }

    /// <summary>The proof photo the office uploads when confirming a payment — opaque storage key
    /// from IFileStorage, never a public URL, same as AdvertisementPayment's own receipt fields.</summary>
    public string ReceiptStorageKey { get; set; } = string.Empty;
    public string ReceiptOriginalFileName { get; set; } = string.Empty;
    public string ReceiptContentType { get; set; } = string.Empty;

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
