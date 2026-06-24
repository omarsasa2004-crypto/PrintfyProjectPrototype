namespace ElRehabPrinting.API.DTOs.Products
{
    public class PricePreviewResponseDto
    {
        public decimal BasePrice { get; set; }
        public decimal OptionModifiersTotal { get; set; }
        public decimal TotalPrice { get; set; }
        public List<ProductOptionDto> SelectedOptions { get; set; } = new();
    }
}
