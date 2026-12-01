namespace Tawzeef.Domain.Enums;

/// <summary>JobSeekerProfile.SocialStatus — confirmed 2026-12-02.</summary>
public enum SocialStatus : byte
{
    Single = 0,
    Married = 1,
    MarriedWithDependents = 2,
}

/// <summary>JobSeekerProfile.ConscriptionStatus — confirmed 2026-12-02. Completed pairs with
/// ConscriptionServiceRating, Exempted pairs with ConscriptionExemptionReason; Deferred has no
/// sub-field.</summary>
public enum ConscriptionStatus : byte
{
    Completed = 0,
    Exempted = 1,
    Deferred = 2,
}

/// <summary>JobSeekerProfile.ConscriptionServiceRating — only meaningful when ConscriptionStatus
/// is Completed. Confirmed 2026-12-02.</summary>
public enum ConscriptionServiceRating : byte
{
    Acceptable = 0,
    Good = 1,
    VeryGood = 2,
    Excellent = 3,
}

/// <summary>JobSeekerProfile.CareerLevel — a coarse, 5-option self-assessment every job seeker
/// picks, regardless of field. Confirmed 2026-12-02 as deliberately separate from
/// DetailedCareerLevel below (two different granularities of the same general idea, both kept —
/// not one replacing the other).</summary>
public enum CareerLevel : byte
{
    Student = 0,
    Experienced = 1,
    Manager = 2,
    SeniorManagement = 3,
    Unspecified = 4,
}

/// <summary>JobSeekerProfile.DetailedCareerLevel — the finer 8-rung seniority ladder from the
/// registration spec's "التدرج الوظيفي" section. Confirmed 2026-12-02: despite that section being
/// headed "للمهندسين" (for engineers), the ladder applies to every job seeker, not just
/// engineering specializations — kept alongside, not instead of, the simpler CareerLevel above.</summary>
public enum DetailedCareerLevel : byte
{
    Intern = 0,
    Junior = 1,
    MidLevel = 2,
    Senior = 3,
    TeamLead = 4,
    SectionHead = 5,
    Manager = 6,
    Consultant = 7,
}
