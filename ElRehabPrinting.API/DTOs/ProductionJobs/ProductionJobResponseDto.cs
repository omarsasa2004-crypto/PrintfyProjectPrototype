namespace ElRehabPrinting.API.DTOs.ProductionJobs
{
    public class ProductionJobResponseDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? AssignedWorkerName {  get; set; } = string.Empty;
        public string SupervisorName { get; set; } = string.Empty;
        public DateOnly EstimatedCompletion {  get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime FinishedAt { get; set; }
        public string? WorkerNotes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
