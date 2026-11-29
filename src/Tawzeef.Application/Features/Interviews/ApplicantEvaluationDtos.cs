using System.ComponentModel.DataAnnotations;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.Interviews;

public class CreateApplicantEvaluationDto
{
    [Required(ErrorMessage = "نتيجة التقييم مطلوبة.")]
    public ApplicantEvaluationOutcome Outcome { get; set; }

    [MaxLength(2000, ErrorMessage = "الملاحظات طويلة أكتر من اللازم.")]
    public string? Notes { get; set; }
}

public class ApplicantEvaluationDto
{
    public Guid Id { get; set; }
    public string Outcome { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime SubmittedAt { get; set; }
}
