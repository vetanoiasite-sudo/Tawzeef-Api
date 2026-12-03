namespace Tawzeef.Domain.Enums;

/// <summary>Confirmed 2026-12-03 (product owner): the required experience on a job ad, matched as a
/// minimum (the lower bound) — 7 years matches "1–3".</summary>
public enum ExperienceRange : byte
{
    NoExperience = 0,
    LessThanOneYear = 1,
    OneToThreeYears = 2,
    ThreeToFiveYears = 3,
    FiveToTenYears = 4,
    TenPlusYears = 5,
}

/// <summary>Confirmed 2026-12-03: the job's working shifts — several allowed, each with from/to.</summary>
public enum WorkShift : byte
{
    Morning = 0,
    Evening = 1,
    FullDay = 2,
    Online = 3,
}
