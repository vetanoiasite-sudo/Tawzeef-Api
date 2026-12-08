using Tawzeef.Application.Features.CommercialAdPackages;
using Tawzeef.Domain.Entities.CommercialAds;

namespace Tawzeef.Application.Features.CommercialAds;

internal static class CommercialAdMapping
{
    public static CommercialAd ApplyFrom(this CommercialAd ad, CreateCommercialAdDto dto)
    {
        ad.CommercialAdPackageId = dto.CommercialAdPackageId;
        ad.Title = dto.Title.Trim();
        ad.ClickThroughUrl = string.IsNullOrWhiteSpace(dto.ClickThroughUrl) ? null : dto.ClickThroughUrl.Trim();
        return ad;
    }

    public static void ApplyFrom(this CommercialAd ad, UpdateCommercialAdDto dto)
    {
        ad.CommercialAdPackageId = dto.CommercialAdPackageId;
        ad.Title = dto.Title.Trim();
        ad.ClickThroughUrl = string.IsNullOrWhiteSpace(dto.ClickThroughUrl) ? null : dto.ClickThroughUrl.Trim();
    }

    public static CommercialAdListItemDto ToListItemDto(
        this CommercialAd ad, string? advertiserName = null, string? officeName = null, CommercialAdPackage? package = null) => new()
    {
        Id = ad.Id,
        Title = ad.Title,
        Status = ad.Status.ToString(),
        SubmittedAt = ad.SubmittedAt,
        PublishedAt = ad.PublishedAt,
        ExpiresAt = ad.ExpiresAt,
        AdvertiserDisplayName = advertiserName,
        OfficeId = ad.OfficeId,
        OfficeName = officeName,
        // The package as this ad bought it (agreed price/level), not its current terms (2026-12-03).
        Package = package?.AsAgreedFor(ad).ToDto(),
    };

    public static CommercialAdDto ToDto(
        this CommercialAd ad, CommercialAdPayment? payment = null, string? officeName = null,
        string? advertiserDisplayName = null, CommercialAdPackage? package = null,
        string? officePaymentContactPhone = null, bool forOffice = false) => new()
    {
        Id = ad.Id,
        Title = ad.Title,
        // Audit 🟡 (2026-12-03): the public image link served every ad, even unpublished/rejected
        // ones, to anyone holding the link. Owner and office now get authenticated paths; the
        // public one (ToPublicDto) serves Published, unexpired ads only.
        ImageUrl = forOffice ? $"/api/office/commercial-ads/{ad.Id}/image" : $"/api/advertiser/commercial-ads/{ad.Id}/image",
        ClickThroughUrl = ad.ClickThroughUrl,
        Status = ad.Status.ToString(),
        SubmittedAt = ad.SubmittedAt,
        ApprovedAt = ad.ApprovedAt,
        RejectionReason = ad.RejectionReason,
        PublishedAt = ad.PublishedAt,
        ExpiresAt = ad.ExpiresAt,
        ClosedAt = ad.ClosedAt,
        OfficeId = ad.OfficeId,
        OfficeName = officeName,
        AdvertiserDisplayName = advertiserDisplayName,
        Payment = payment is null ? null : new CommercialAdPaymentDto
        {
            Id = payment.Id,
            PaymentStatus = payment.PaymentStatus.ToString(),
            Amount = payment.Amount,
            Currency = payment.Currency,
            PaymentMethod = payment.PaymentMethod,
            PaidAt = payment.PaidAt,
            ReceiptUrl = $"/api/office/commercial-ads/payments/{payment.Id}/receipt",
            IsOldPrice = AgreedCommercialPackageTerms.IsOldPrice(payment.Amount, payment.Currency, package),
            CurrentPackagePrice = AgreedCommercialPackageTerms.IsOldPrice(payment.Amount, payment.Currency, package) ? package!.Price : null,
        },
        // The package as this ad bought it (agreed price/level), not its current terms (2026-12-03).
        Package = package?.AsAgreedFor(ad).ToDto(),
        PlacementLevel = ad.PlacementLevel,
        OfficePaymentContactPhone = officePaymentContactPhone,
    };

    public static PublicCommercialAdDto ToPublicDto(this CommercialAd ad) => new()
    {
        Id = ad.Id,
        ImageUrl = $"/api/commercial-ads/{ad.Id}/image",
        ClickThroughUrl = ad.ClickThroughUrl,
    };
}
