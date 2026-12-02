namespace Tawzeef.Domain.Enums;

/// <summary>خطوات التسجيل لطالب العمل.docx item 12: "اللغات — المستوى فى اللغة: القراءة - الكتابة
/// - الاستماع - التحدث" — the doc specifies four separate skills per language but no fixed scale
/// for rating them; this 5-level scale is a reasonable default, same role as CareerLevel's own
/// scale for a field the doc names without enumerating its options.</summary>
public enum LanguageProficiencyLevel : byte
{
    Weak = 0,
    Fair = 1,
    Good = 2,
    VeryGood = 3,
    Excellent = 4,
}
