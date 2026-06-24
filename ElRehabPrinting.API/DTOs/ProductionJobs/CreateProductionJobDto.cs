namespace ElRehabPrinting.API.DTOs.ProductionJobs
{
    public class CreateProductionJobDto
    {
        public int OrderId { get; set; }
        public int? AssignedWorkerId { get; set; }
        public DateOnly EstimatedCompletion { get; set; } 
        public string? WorkerNotes { get; set; }
        
     }
}
