namespace ElRehabPrinting.API.DTOs.ProductionJobs
{
    public class StockCheckItemDto
    {
        public int InventoryItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public decimal Required { get; set; }
        public decimal Available { get; set; }
        public bool IsEnough { get; set; }
    }
}
