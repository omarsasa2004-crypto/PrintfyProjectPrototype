using ElRehabPrinting.API.Models;
namespace ElRehabPrinting.API.Repostitories.Interfaces
{
    public interface IOrderRepository:IGenericRepository<Order>
    {
        Task<Order?> GetWithDetailsAsync(int orderId);
        Task<IEnumerable<Order>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Order>> GetPendingOrdersAsync();
        Task<IEnumerable<Order>> GetByStatusAsync(string status);
        Task<bool> HasProductionJobAsync(int orderId);
    }
}
