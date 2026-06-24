namespace ElRehabPrinting.API.DTOs.Payments
{
    public class MarkPaidDto
    {
        public string TransactionReference { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
