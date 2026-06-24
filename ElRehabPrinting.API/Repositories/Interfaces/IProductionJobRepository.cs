using ElRehabPrinting.API.Models;
namespace ElRehabPrinting.API.Repostitories.Interfaces
{
    public interface IProductionJobRepository:IGenericRepository<ProductionJob>
    {
        Task<ProductionJob?> GetWithDetailsAsync(int jobId);
        Task<IEnumerable<ProductionJob>> GetByWorkerAsync(int workerId);
        Task<IEnumerable<ProductionJob>> GetByStatusAsync(string status);
        Task<ProductionJob?> GetByOrderIdAsync(int orderId);
    }
}
