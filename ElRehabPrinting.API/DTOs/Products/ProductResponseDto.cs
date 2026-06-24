namespace ElRehabPrinting.API.DTOs.Products
{
    public class ProductResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Thumbnail_Price { get; set; }
        public bool Is_Active { get; set; }
        public DateTime Created_At { get; set; }
        public List<ProductOptionDto> Options { get; set; } = new();

    }
}
