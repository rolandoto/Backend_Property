namespace RealEstateAPI.DTOs;

public class PropertyDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public long Price { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public string PrimaryImageUrl { get; set; } = string.Empty;
}
