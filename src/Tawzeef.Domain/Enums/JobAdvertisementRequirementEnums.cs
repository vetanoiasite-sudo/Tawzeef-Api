namespace Tawzeef.Domain.Enums;

/// <summary>JobAdvertisement.RequiredEducationLevel — confirmed 2026-12-02. One ordinal ladder that
/// flattens JobSeekerProfile's EducationLevel + BasicEducationStage, so "at least" compares by value.</summary>
public enum RequiredEducationLevel : byte
{
    Primary = 0,
    Preparatory = 1,
    Secondary = 2,
    Intermediate = 3,
    PostIntermediate = 4,
    Higher = 5,
    Postgraduate = 6,
}

/// <summary>JobAdvertisement.RequiredConscription — confirmed 2026-12-02. Only ever applied to male
/// job seekers.</summary>
public enum ConscriptionRequirement : byte
{
    CompletedOnly = 0,
    CompletedOrExempted = 1,
}
