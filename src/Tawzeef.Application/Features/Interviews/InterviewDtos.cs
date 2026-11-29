using System.ComponentModel.DataAnnotations;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.Interviews;

public class CreateInterviewDto
{
    public DateTime? ScheduledAt { get; set; }

    [MaxLength(500, ErrorMessage = "تفاصيل المكان أو الاجتماع طويلة أكتر من اللازم.")]
    public string? LocationOrMeetingDetails { get; set; }
}

public class UpdateInterviewDto
{
    public DateTime? ScheduledAt { get; set; }

    [MaxLength(500, ErrorMessage = "تفاصيل المكان أو الاجتماع طويلة أكتر من اللازم.")]
    public string? LocationOrMeetingDetails { get; set; }

    /// <summary>Null keeps the current status (a plain reschedule); otherwise must be one of the
    /// three terminal values — WORKFLOWS_AND_STATE_MACHINES.md §8.</summary>
    public InterviewStatus? Status { get; set; }
}

public class InterviewDto
{
    public Guid Id { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public string? LocationOrMeetingDetails { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class CreateInterviewReportDto
{
    [Required(ErrorMessage = "لازم تحدد الحضور.")]
    public AttendanceResult Attendance { get; set; }

    [MaxLength(100, ErrorMessage = "نتيجة المقابلة طويلة أكتر من اللازم.")]
    public string? InterviewResult { get; set; }

    [MaxLength(2000, ErrorMessage = "تقييم صاحب العمل طويل أكتر من اللازم.")]
    public string? EmployerEvaluation { get; set; }

    [MaxLength(1000, ErrorMessage = "نقاط القوة طويلة أكتر من اللازم.")]
    public string? Strengths { get; set; }

    [MaxLength(1000, ErrorMessage = "الملاحظات على المرشح طويلة أكتر من اللازم.")]
    public string? Concerns { get; set; }

    [MaxLength(1000, ErrorMessage = "التوصية طويلة أكتر من اللازم.")]
    public string? Recommendation { get; set; }

    [MaxLength(2000, ErrorMessage = "الملاحظات طويلة أكتر من اللازم.")]
    public string? Notes { get; set; }
}

public class InterviewReportDto
{
    public Guid Id { get; set; }
    public string Attendance { get; set; } = string.Empty;
    public string? InterviewResult { get; set; }
    public string? EmployerEvaluation { get; set; }
    public string? Strengths { get; set; }
    public string? Concerns { get; set; }
    public string? Recommendation { get; set; }
    public string? Notes { get; set; }
    public DateTime CreationDate { get; set; }
}
