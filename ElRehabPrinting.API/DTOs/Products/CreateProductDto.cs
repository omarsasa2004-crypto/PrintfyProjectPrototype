namespace ElRehabPrinting.API.DTOs.Products
{
    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Thumbnail_Price { get; set; }
    }
}
