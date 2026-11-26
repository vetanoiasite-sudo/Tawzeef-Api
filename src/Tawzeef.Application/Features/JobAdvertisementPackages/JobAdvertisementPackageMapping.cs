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

    public static JobAdvertisementPackage ToEntity(this CreateJobAdvertisementPackageDto dto, Guid officeId) => new()
    {
        Id = Guid.NewGuid(),
        OfficeId = officeId,
        Name = dto.Name.Trim(),
        Level = dto.Level,
        Price = dto.Price,
        Currency = dto.Currency.Trim().ToUpperInvariant(),
        CvViewLimit = dto.CvViewLimit,
        DurationDays = dto.DurationDays,
    };

    public static void ApplyUpdate(this JobAdvertisementPackage p, UpdateJobAdvertisementPackageDto dto)
    {
        p.Name = dto.Name.Trim();
        p.Level = dto.Level;
        p.Price = dto.Price;
        p.Currency = dto.Currency.Trim().ToUpperInvariant();
        p.CvViewLimit = dto.CvViewLimit;
        p.DurationDays = dto.DurationDays;
    }
}
