using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using Microsoft.EntityFrameworkCore;
using ElRehabPrinting.API.Data;

namespace ElRehabPrinting.API.Repostitories.Implementations
{
    public class InventoryRepository : GenericRepository<InventoryItem>, IInventoryRepository 
    {
        public InventoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<InventoryItem?> GetByNameAsync(string name)
        {
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(i => i.Name == name);
        }

        public async Task<IEnumerable<InventoryItem>> GetLowStockItemsAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(i => i.Quantity_In_Stock <= i.Reorder_Threshold)
                .ToListAsync();
        }

        public async Task<InventoryItem?> GetWithRequirementsAsync(int itemId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(m=>m.MaterialRequirements)
                .ThenInclude(r => r.Product)
                .FirstOrDefaultAsync(i => i.Id == itemId);
        }
    }
}
