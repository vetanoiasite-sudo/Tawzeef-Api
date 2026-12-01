using Tawzeef.Domain.Entities.Advertisers;
using Tawzeef.Domain.Entities.Offices;

namespace Tawzeef.Application.Features.Advertisers;

internal static class AdvertiserMapping
{
    public static AdvertiserProfileDto ToDto(this Advertiser a) => new()
    {
        Id = a.Id,
        DisplayName = a.DisplayName,
        RepresentativeName = a.RepresentativeName,
        CompanyPhone = a.CompanyPhone,
        CompanyEmail = a.CompanyEmail,
        LogoUrl = a.LogoStorageKey is null ? null : $"/api/advertiser/{a.Id}/logo",
    };

    public static AdvertiserOfficeStatusDto ToDto(this AdvertiserOfficeApplication a, EmploymentOffice? office = null) => new()
    {
        OfficeId = a.OfficeId,
        OfficeName = office?.ArName ?? office?.Name ?? string.Empty,
        City = office?.City,
        VerificationStatus = a.VerificationStatus.ToString(),
    };
}
