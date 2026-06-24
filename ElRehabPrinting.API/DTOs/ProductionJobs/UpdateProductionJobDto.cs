namespace ElRehabPrinting.API.DTOs.ProductionJobs
{
    public class UpdateProductionJobDto
    {
        public int? AssignedWorkerId { get; set; }
        public DateOnly EstimatedCompletion {  get; set; }
        public string? WorkerNotes { get; set; }
    }
}
