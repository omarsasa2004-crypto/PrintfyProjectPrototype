using ElRehabPrinting.API.DTOs.ProductionJobs;

public interface IProductionJobService
{
    Task<IEnumerable<ProductionJobSummaryDto>> GetAllAsync(int requesterId, string requesterRole);
    Task<ProductionJobResponseDto> GetByIdAsync(int jobId);
    Task<IEnumerable<ProductionJobSummaryDto>> GetMyJobsAsync(int workerId);
    Task<StockCheckResultDto> CheckStockAsync(int orderId);
    Task<ProductionJobResponseDto> CreateAsync(CreateProductionJobDto dto, int supervisorId);
    Task StartJobAsync(int jobId, int actorId, string actorRole, string? ipAddress);
    Task FinishJobAsync(int jobId, int actorId, string actorRole);
    Task<ProductionJobResponseDto> UpdateAsync(int jobId, UpdateProductionJobDto dto);
}