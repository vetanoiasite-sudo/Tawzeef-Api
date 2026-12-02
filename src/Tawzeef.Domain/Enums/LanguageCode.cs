namespace Tawzeef.Domain.Enums;

/// <summary>Confirmed 2026-12-02: fixed language list shared by JobSeekerLanguage and
/// JobAdvertisementLanguageRequirement. Other (job seeker only) carries a free-text name.</summary>
public enum LanguageCode : byte
{
    Arabic = 0,
    English = 1,
    French = 2,
    German = 3,
    Italian = 4,
    Spanish = 5,
    Chinese = 6,
    Russian = 7,
    Turkish = 8,
    Other = 9,
}
