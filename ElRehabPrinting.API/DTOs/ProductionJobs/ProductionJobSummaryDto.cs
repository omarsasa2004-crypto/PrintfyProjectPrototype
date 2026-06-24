namespace ElRehabPrinting.API.DTOs.ProductionJobs
{
    public class ProductionJobSummaryDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }   
        public string ProductName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? AssignedWorkerName {  get; set; } 
        public DateOnly EstimatedCompletion { get; set; }

    }
}
