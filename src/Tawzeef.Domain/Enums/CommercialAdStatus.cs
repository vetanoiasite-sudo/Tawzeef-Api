namespace Tawzeef.Domain.Enums;

/// <summary>peppy-greeting-lighthouse.md's plan §3 — mirrors JobAdvertisementStatus, trimmed to
/// what a commercial ad actually needs: no category/salary workflow, and payment confirmation
/// goes straight ApprovedAwaitingPayment -> Published in one action (JobAdvertisementReviewService.
/// ConfirmPaymentAsync's own convention — no separate PaymentPending/Paid steps).</summary>
public enum CommercialAdStatus : byte
{
    Draft = 0,
    SubmittedForReview = 1,
    UnderReview = 2,
    Rejected = 3,
    ApprovedAwaitingPayment = 4,
    Published = 5,
    Paused = 6,
    Expired = 7,

    /// <summary>Closed by the office after refunding the advertiser (2026-12-08) — no longer shown
    /// anywhere public, never re-opened.</summary>
    Closed = 8,
}
