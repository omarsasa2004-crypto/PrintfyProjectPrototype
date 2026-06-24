using ElRehabPrinting.API.Models;
namespace ElRehabPrinting.API.Repostitories.Interfaces
{
    public interface IInventoryRepository:IGenericRepository<InventoryItem>
    {
        Task<InventoryItem?> GetByNameAsync(string name);
        Task<IEnumerable<InventoryItem>> GetLowStockItemsAsync();
        Task<InventoryItem?> GetWithRequirementsAsync(int itemId);
    }
}
