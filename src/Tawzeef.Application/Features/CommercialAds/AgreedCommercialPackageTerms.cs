using Tawzeef.Domain.Entities.CommercialAds;

namespace Tawzeef.Application.Features.CommercialAds;

/// <summary>Confirmed 2026-12-03 (product owner): a commercial ad keeps the package terms it was
/// created with (CommercialAd.PackagePrice's doc comment) — same rule as job ads.</summary>
public static class AgreedCommercialPackageTerms
{
    public static void SnapshotPackage(this CommercialAd ad, CommercialAdPackage package)
    {
        ad.PackagePrice = package.Price;
        ad.PackageCurrency = package.Currency;
        ad.PackageDurationDays = package.DurationDays;
        ad.PackageLevel = package.Level;
    }

    /// <summary>The package as THIS ad bought it — detached copy for display; live values only on
    /// pre-snapshot rows.</summary>
    public static CommercialAdPackage AsAgreedFor(this CommercialAdPackage package, CommercialAd ad) => new()
    {
        Id = package.Id,
        OfficeId = package.OfficeId,
        Name = package.Name,
        Level = ad.PackageLevel ?? package.Level,
        Price = ad.PackagePrice ?? package.Price,
        Currency = ad.PackageCurrency ?? package.Currency,
        DurationDays = ad.PackageDurationDays ?? package.DurationDays,
        IsActive = package.IsActive,
    };

    public static bool IsOldPrice(decimal amount, string currency, CommercialAdPackage? currentPackage) =>
        currentPackage is not null && (amount != currentPackage.Price || !string.Equals(currency, currentPackage.Currency, StringComparison.OrdinalIgnoreCase));
}
