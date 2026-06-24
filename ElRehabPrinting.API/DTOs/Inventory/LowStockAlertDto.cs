namespace ElRehabPrinting.API.DTOs.Inventory
{
    public class LowStockAlertDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal QuantityInStock { get; set; }
        public decimal ReorderThreshold { get; set; }
        public decimal Deficit {  get; set; }
    }
}
