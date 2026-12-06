namespace Tawzeef.Domain.Common;

/// <summary>Egypt's 27 governorates, exactly as the open-source `egydata` npm package (v1.1.1,
/// dist/data/governorates.json) lists them, in its order — generated from that file, do not edit
/// by hand. DbInitializer syncs the Governorates table to this list on every startup (missing
/// rows added, DisplayOrder set to this order, anything not here switched off), so every
/// governorate dropdown in the app shows the package's data. Nothing reads this list directly at
/// runtime — every "pick a governorate" UI goes through the database table.</summary>
public static class EgyptGovernorateSeed
{
    public static readonly IReadOnlyList<string> Names =
    [
        "القاهرة",
        "الإسكندرية",
        "الجيزة",
        "بورسعيد",
        "السويس",
        "الدقهلية",
        "الشرقية",
        "القليوبية",
        "كفر الشيخ",
        "الغربية",
        "المنوفية",
        "البحيرة",
        "الإسماعيلية",
        "دمياط",
        "الفيوم",
        "بني سويف",
        "المنيا",
        "أسيوط",
        "سوهاج",
        "قنا",
        "الأقصر",
        "أسوان",
        "البحر الأحمر",
        "الوادي الجديد",
        "مطروح",
        "شمال سيناء",
        "جنوب سيناء",
    ];
}
