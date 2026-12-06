using Tawzeef.Domain.Common;
using Tawzeef.Domain.Entities.CommercialAds;

namespace Tawzeef.Application.Features.CommercialAdPackages;

internal static class CommercialAdPackageMapping
{
    public static CommercialAdPackageDto ToDto(this CommercialAdPackage p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Level = p.Level,
        Price = p.Price,
        Currency = p.Currency,
        DurationDays = p.DurationDays,
        IsActive = p.IsActive,
        Placements = [.. CommercialAdPlacementRules.PlacementsForLevel(p.Level)],
    };

    public static void ApplyUpdate(this CommercialAdPackage p, UpdateCommercialAdPackageDto dto)
    {
        p.Price = dto.Price;
        p.DurationDays = dto.DurationDays;
    }
}
