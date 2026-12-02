namespace Tawzeef.Domain.Enums;

/// <summary>JobSeekerCourse.Kind — distinguishes a training (self-reported, dated by month/year
/// achieved) from a certificate (carries a Grade instead). Confirmed 2026-12-02.</summary>
public enum JobSeekerCourseKind : byte
{
    Training = 0,
    Certificate = 1,
}
