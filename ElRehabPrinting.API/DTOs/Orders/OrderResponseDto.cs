using ElRehabPrinting.API.DTOs.DesignFiles;
using ElRehabPrinting.API.DTOs.Payments;
using ElRehabPrinting.API.DTOs.ProductionJobs;
using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.DTOs.Orders
{
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty ;
        public string? Notes { get; set; }
        public string? RejectionReason { get; set; }
        public string ApprovedByName { get; set; } = string.Empty;
        public DateTime ApprovedAt { get; set; }
        public DateTime CreatedAt {  get; set; }
        public List<OrderOptionResponseDto> Options { get; set; } = new();
        public DesignFileResponseDto? DesignFile { get; set; }
        public PaymentResponseDto? Payment { get; set; }
        public ProductionJobSummaryDto? ProductionJob {  get; set; }


    }
}
