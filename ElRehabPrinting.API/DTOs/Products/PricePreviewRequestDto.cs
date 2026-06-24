namespace ElRehabPrinting.API.DTOs.Products
{
    public class PricePreviewRequestDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public List<int> SelectedOptionIds { get; set; } = new ();

    }
}
