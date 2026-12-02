namespace Tawzeef.Application.Features.JobTitles;

public class JobTitleOptionDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}
