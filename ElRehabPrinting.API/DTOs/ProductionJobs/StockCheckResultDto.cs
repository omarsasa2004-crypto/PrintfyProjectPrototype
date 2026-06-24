namespace ElRehabPrinting.API.DTOs.ProductionJobs
{
    public class StockCheckResultDto
    {
        public bool IsAvailable { get; set; }
        public List<StockCheckItemDto> Items { get; set; } = new();
    }
}
