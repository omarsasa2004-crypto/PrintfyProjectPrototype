using ElRehabPrinting.API.Models;
namespace ElRehabPrinting.API.Repostitories.Interfaces
{
    public interface IPurchaseRepository:IGenericRepository<Purchase> 
    {
        Task<IEnumerable<Purchase>> GetByInventoryItemAsync(int itemId);
        Task<IEnumerable<Purchase>> GetByRecorderAsync(int userId);
        Task<Purchase?> GetWithDetailsAsync(int purchaseId);
    }
}
