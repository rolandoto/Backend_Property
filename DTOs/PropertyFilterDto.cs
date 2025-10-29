namespace RealEstateAPI.DTOs;

public class PropertyFilterDto
{
    public string? Query { get; set; }
    public long? MinPrice { get; set; }
    public long? MaxPrice { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
