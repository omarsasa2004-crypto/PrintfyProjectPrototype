namespace ElRehabPrinting.API.DTOs.Purchases
{
    public class CreatePurchaseDto
    {
        public int InventoryItemId { get; set; }
        public decimal QuantityPurchased { get; set; }
        public decimal UnitCost {  get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public DateTime PurchasedDate { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;

    }
}
