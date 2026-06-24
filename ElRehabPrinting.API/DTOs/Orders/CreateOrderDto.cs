namespace ElRehabPrinting.API.DTOs.Orders
{
    public class CreateOrderDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string? Notes { get; set; }
        public List<int> SelectedOptionIds { get; set; } = new();

    }
}
       