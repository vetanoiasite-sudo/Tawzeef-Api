using Tawzeef.Domain.Common;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Domain.Entities.JobAdvertisements;

/// <summary>Money the office paid back for an ad (confirmed 2026-12-08): the ad's officer (job ads
/// → مسئول الإعلانات الوظيفية, commercial → مسئول الإعلانات التجارية) refunds all or part of the
/// payment with a transfer image; the ad closes, and the accounts table shows the refund as a red,
/// negative row deducted from the totals. The payment row itself stays Paid (marking it Refunded
/// would re-lock the employer's applicant data and drop it from the accounts history) — this row is
/// the record of the money going out. At most one refund per payment (unique PaymentId).</summary>
public class AdvertisementRefund : IEntity
{
    public Guid Id { get; set; }

    public Guid OfficeId { get; set; }
    public AdvertisementKind Kind { get; set; }

    /// <summary>AdvertisementPayment.Id (Kind = Job) or CommercialAdPayment.Id (Kind = Commercial).</summary>
    public Guid PaymentId { get; set; }

    /// <summary>JobAdvertisement.Id or CommercialAd.Id.</summary>
    public Guid AdvertisementId { get; set; }

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EGP";

    /// <summary>Set when the refund was entered as a percentage of the payment.</summary>
    public decimal? Percent { get; set; }

    public DateTime RefundedAt { get; set; }
    public Guid RefundedBy { get; set; }

    /// <summary>The transfer image proving the money was sent back — private file (IFileStorage).</summary>
    public string ReceiptStorageKey { get; set; } = string.Empty;
    public string ReceiptOriginalFileName { get; set; } = string.Empty;
    public string ReceiptContentType { get; set; } = string.Empty;

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
