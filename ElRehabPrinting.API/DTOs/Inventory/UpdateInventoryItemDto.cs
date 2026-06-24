namespace ElRehabPrinting.API.DTOs.Inventory
{
    public class UpdateInventoryItemDto
    {
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal UnitCost { get; set; }
        public string SupplierName { get; set; }
        public decimal ReorderThreshold { get; set; }
    }
}
