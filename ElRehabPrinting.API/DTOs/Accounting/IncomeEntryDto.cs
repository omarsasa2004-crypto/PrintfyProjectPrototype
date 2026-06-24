namespace ElRehabPrinting.API.DTOs.Accounting
{
    public class IncomeEntryDto
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public DateTime PaidAt { get; set; }
    }
}
