using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Repostitories.Implementations
{
    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<Payment?> GetByOrderIdAsync(int orderId)
        {
            return await _dbSet
                 .AsNoTracking()
                 .FirstOrDefaultAsync(p => p.Order_Id == orderId);
        }

        public async Task<IEnumerable<Payment>> GetByStatusAsync(string status)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(p => p.Payment_Status == status)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(p => p.User_Id == userId)
                .ToListAsync();
        }

        public Task<Payment?> GetWithDetailsAsync(int paymentId)
        {
            return _dbSet
                .AsNoTracking()
                .Include(p => p.Order)
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == paymentId);
        }
    }
}
