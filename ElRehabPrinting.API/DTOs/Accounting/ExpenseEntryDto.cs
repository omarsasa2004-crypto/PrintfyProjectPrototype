namespace ElRehabPrinting.API.DTOs.Accounting
{
    public class ExpenseEntryDto
    {
        public int PurchaseId { get; set; }
        public string InventoryItemName { get; set; } = string.Empty;
        public decimal TotalCost { get; set; }
        public DateTime PurchasedDate { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
    }
}
