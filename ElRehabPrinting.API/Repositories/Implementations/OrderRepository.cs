using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Repostitories.Implementations
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Order>> GetByUserIdAsync(int userId)
        {
            return await _dbSet.AsNoTracking().Where(o => o.User_Id == userId).ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetByStatusAsync(string status)
        {
           return await _dbSet.AsNoTracking().Where(o => o.Order_Status == status).ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetPendingOrdersAsync()
        {
            return await _dbSet.AsNoTracking().Where(o => o.Order_Status == "PENDING").ToListAsync(); 
        }

        public async Task<Order?> GetWithDetailsAsync(int orderId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.Approver)
                .Include(o => o.DesignFile)
                .Include(o => o.OrderOptions)
                .Include(o => o.ProductionJob)
                .Include(o => o.Payment)
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<bool> HasProductionJobAsync(int orderId)
        {
            return await _dbSet.AsNoTracking().AnyAsync(o => o.Id == orderId && o.ProductionJob != null);
        }
    }
}
