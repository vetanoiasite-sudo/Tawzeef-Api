using System.ComponentModel.DataAnnotations;

namespace Tawzeef.Application.Features.Employers;

public class RespondEmployerHiringFollowUpDto
{
    [Required(ErrorMessage = "لازم تحدد رأيك في المرشح.")]
    public bool Satisfied { get; set; }

    [MaxLength(2000, ErrorMessage = "الملاحظات طويلة أكتر من اللازم.")]
    public string? Notes { get; set; }
}
