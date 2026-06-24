namespace ElRehabPrinting.API.DTOs.Orders
{
    public class OrderOptionResponseDto
    {
        public string OptionName { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public decimal PriceModifier { get; set; }
    }
}
