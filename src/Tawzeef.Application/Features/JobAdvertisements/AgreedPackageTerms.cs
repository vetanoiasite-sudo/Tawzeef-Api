using Tawzeef.Domain.Entities.JobAdvertisements;

namespace Tawzeef.Application.Features.JobAdvertisements;

/// <summary>Confirmed 2026-12-03 (product owner): an ad keeps the package terms it was created with
/// (JobAdvertisement.PackagePrice's doc comment).</summary>
public static class AgreedPackageTerms
{
    /// <summary>Copies the package's current terms onto the ad — at creation, renewal, or when the
    /// employer switches to a different package (only allowed before publication).</summary>
    public static void SnapshotPackage(this JobAdvertisement ad, JobAdvertisementPackage package)
    {
        ad.PackagePrice = package.Price;
        ad.PackageCurrency = package.Currency;
        ad.PackageDurationDays = package.DurationDays;
        ad.CvViewLimit = package.CvViewLimit;
    }

    /// <summary>The package as THIS ad bought it — a detached copy carrying the ad's agreed price,
    /// currency and duration, for display. Falls back to the live package on pre-snapshot rows.</summary>
    public static JobAdvertisementPackage AsAgreedFor(this JobAdvertisementPackage package, JobAdvertisement ad) => new()
    {
        Id = package.Id,
        OfficeId = package.OfficeId,
        Name = package.Name,
        Level = package.Level,
        Price = ad.PackagePrice ?? package.Price,
        Currency = ad.PackageCurrency ?? package.Currency,
        CvViewLimit = ad.CvViewLimit,
        DurationDays = ad.PackageDurationDays ?? package.DurationDays,
        IsActive = package.IsActive,
    };

    /// <summary>A payment made at a price that's no longer the package's current price — flagged
    /// "سعر قديم" in the office's accounts (product owner, 2026-12-03).</summary>
    public static bool IsOldPrice(decimal amount, string currency, JobAdvertisementPackage? currentPackage) =>
        currentPackage is not null && (amount != currentPackage.Price || !string.Equals(currency, currentPackage.Currency, StringComparison.OrdinalIgnoreCase));
}
