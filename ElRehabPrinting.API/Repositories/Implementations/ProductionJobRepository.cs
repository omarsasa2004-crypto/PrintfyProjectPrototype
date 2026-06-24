using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Repostitories.Implementations
{
    public class ProductionJobRepository : GenericRepository<ProductionJob>, IProductionJobRepository
    {
        public ProductionJobRepository(AppDbContext context):base(context)
        {
        }
        public async Task<ProductionJob?> GetByOrderIdAsync(int orderId)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Order_Id == orderId);
        }

        public async Task<IEnumerable<ProductionJob>> GetByStatusAsync(string status)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(p=>p.Production_Status==status)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductionJob>> GetByWorkerAsync(int workerId)
        {
           return await _dbSet
                .AsNoTracking()
                .Where(p=>p.Assigned_Worker_Id==workerId)
                .ToListAsync();
        }

        public async Task<ProductionJob?> GetWithDetailsAsync(int jobId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(p => p.Order)
                .Include(p => p.AssignedWorker)
                .Include(p => p.CreatedBySupervisor)
                .FirstOrDefaultAsync(p => p.Id == jobId);
        }
    }
}
