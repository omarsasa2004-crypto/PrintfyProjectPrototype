namespace ElRehabPrinting.API.DTOs.Orders
{
    public class UpdateOrderDto
    {
        public string? Notes { get; set; }
        public List<int> SelectedOptionIds { get; set; } = new();
    }
}
