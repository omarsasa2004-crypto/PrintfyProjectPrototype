using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Repostitories.Interfaces
{
    public interface IPaymentRepository:IGenericRepository<Payment>
    {
        Task<Payment?> GetByOrderIdAsync(int orderId);
        Task<IEnumerable<Payment>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Payment>> GetByStatusAsync(string status);
        Task<Payment?> GetWithDetailsAsync(int paymentId);
    }
}
