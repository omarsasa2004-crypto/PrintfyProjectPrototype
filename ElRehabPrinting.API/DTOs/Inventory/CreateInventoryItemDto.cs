namespace ElRehabPrinting.API.DTOs.Inventory
{
    public class CreateInventoryItemDto
    {
        public string Name { get; set; } = string.Empty;
        public string Unit {  get; set; } = string.Empty;
        public decimal QuantityInStock { get; set; }
        public decimal ReorderThreshold { get; set; }
        public decimal UnitCost { get; set; }
        public string SupplierName { get; set; } = string.Empty;

    }
}
