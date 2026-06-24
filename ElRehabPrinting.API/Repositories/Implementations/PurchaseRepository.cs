using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Data;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Repostitories.Implementations
{
    public class PurchaseRepository : GenericRepository<Purchase>, IPurchaseRepository
    {
        public PurchaseRepository(AppDbContext context):base(context)
        {

        }
        public async Task<IEnumerable<Purchase>> GetByInventoryItemAsync(int itemId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(p => p.Inventory_Item_Id == itemId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Purchase>> GetByRecorderAsync(int userId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(p=>p.Recorder_By==userId)
                .ToListAsync();
        }

        public async Task<Purchase?> GetWithDetailsAsync(int purchaseId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(p=>p.RecordedByUser)
                .Include(p=>p.InventoryItem)
                .FirstOrDefaultAsync(p => p.Id == purchaseId);
        }
    }
}
