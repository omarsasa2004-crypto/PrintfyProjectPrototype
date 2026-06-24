namespace ElRehabPrinting.API.DTOs.Products
{
    public class ProductMaterialDto
    {
        public int InventoryItemId { get; set; }
        public decimal QuantityPerUnit { get; set; }
        public string? Notes { get; set; } 
    }
}
