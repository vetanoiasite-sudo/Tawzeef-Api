namespace Tawzeef.Domain.Common;

/// <summary>The platform's broad job sectors, seeded once into the JobCategory table by
/// DbInitializer — same idempotent pattern as EgyptGovernorateSeed.Names (insert any name not
/// already present, never touch existing rows). Confirmed 2026-12-02: this list stays at the
/// broad-sector granularity the first 10 rows already established (e.g. "هندسة وإنتاج", not a
/// specific title like "مهندس مدني") — a job seeker's/job ad's specific title is free text
/// (JobSeekerProfile.JobTitle / JobAdvertisement.Title), not a JobCategory row. The three new
/// entries at the end fill sectors خطوات التسجيل لطالب العمل.docx's §15 job-title list covers that
/// the original 10 rows didn't have a home for.</summary>
public static class JobCategorySeed
{
    /// <summary>Confirmed 2026-12-02: the only category whose job ads may require a
    /// DetailedCareerLevel (the "للمهندسين" ladder).</summary>
    public const string EngineeringCategoryName = "هندسة وإنتاج";

    public static readonly IReadOnlyList<string> Names =
    [
        "تكنولوجيا المعلومات",
        "محاسبة ومالية",
        "مبيعات وتسويق",
        "خدمة العملاء",
        "إداري وسكرتارية",
        "هندسة وإنتاج",
        "المطاعم والضيافة",
        "صحة وتمريض",
        "لوجستيات ونقل",
        "محاماة وقانون",
        "التصميم والإبداع",
        "التعليم والتدريب",
        "الحرف والخدمات المعاونة",
    ];
}
