namespace Tawzeef.Application.Features.Cities;

public class CityDto
{
    public Guid Id { get; set; }
    public Guid GovernorateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}
