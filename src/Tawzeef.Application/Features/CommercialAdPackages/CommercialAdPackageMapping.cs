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

    public static CommercialAdPackage ToEntity(this CreateCommercialAdPackageDto dto, Guid officeId) => new()
    {
        Id = Guid.NewGuid(),
        OfficeId = officeId,
        Name = dto.Name.Trim(),
        Level = dto.Level,
        Price = dto.Price,
        Currency = dto.Currency.Trim().ToUpperInvariant(),
        DurationDays = dto.DurationDays,
    };

    public static void ApplyUpdate(this CommercialAdPackage p, UpdateCommercialAdPackageDto dto)
    {
        p.Name = dto.Name.Trim();
        p.Level = dto.Level;
        p.Price = dto.Price;
        p.Currency = dto.Currency.Trim().ToUpperInvariant();
        p.DurationDays = dto.DurationDays;
    }
}
