using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Data;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Repostitories.Implementations
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<Product>> GetActiveAsync()
        {
            return await _dbSet.Where(p => p.Is_Active).ToListAsync();
        }

        public async Task<Product?> GetWithMaterialRequirementsAsync(int productId)
        {
            return await _dbSet.Include(p => p.MaterialRequirements)
                .ThenInclude(m => m.InventoryItem)
                .FirstOrDefaultAsync(p => p.Id == productId);
        }
    }
}
