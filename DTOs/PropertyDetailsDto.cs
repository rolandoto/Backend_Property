namespace MillionRealEstate.DTOs
{
    public class PropertyDetailsDto
    {
        public string IdProperty { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string CodeInternal { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? PrimaryImage { get; set; }
        public OwnerDto? Owner { get; set; }
        public List<PropertyTraceDto> Traces { get; set; } = new();
    }

    public class OwnerDto
    {
        public string IdOwner { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
    }

    public class PropertyTraceDto
    {
        public string IdPropertyTrace { get; set; } = string.Empty;
        public DateTime DateSale { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public decimal Tax { get; set; }
    }
}
