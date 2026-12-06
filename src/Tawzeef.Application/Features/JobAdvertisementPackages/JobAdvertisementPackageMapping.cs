using Tawzeef.Domain.Entities.JobAdvertisements;

namespace Tawzeef.Application.Features.JobAdvertisementPackages;

internal static class JobAdvertisementPackageMapping
{
    public static JobAdvertisementPackageDto ToDto(this JobAdvertisementPackage p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Level = p.Level,
        Price = p.Price,
        Currency = p.Currency,
        CvViewLimit = p.CvViewLimit,
        DurationDays = p.DurationDays,
        IsActive = p.IsActive,
    };

    public static void ApplyUpdate(this JobAdvertisementPackage p, UpdateJobAdvertisementPackageDto dto)
    {
        p.Price = dto.Price;
        p.CvViewLimit = dto.CvViewLimit;
        p.DurationDays = dto.DurationDays;
    }
}
