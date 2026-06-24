using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Repostitories.Implementations
{
    public class DesignFileRepository : GenericRepository<DesignFile>, IDesignFileRepository
    {
        public DesignFileRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<DesignFile?> GetByOrderIdAsync(int orderId)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Order_Id == orderId);
        }

        public async Task<IEnumerable<DesignFile>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(d=>d.User_Id == userId)
                .ToListAsync();

        }

        public async Task<DesignFile?> GetWithDetailsAsync(int designFileId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(d => d.Uploaded_By)
                .Include(d => d.Order)
                .FirstOrDefaultAsync(d => d.Id == designFileId);
        }
    }
}
