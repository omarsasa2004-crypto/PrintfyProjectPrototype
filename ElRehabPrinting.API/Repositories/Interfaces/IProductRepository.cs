using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Repostitories.Interfaces
{
    public interface IProductRepository:IGenericRepository<Product>
    {
        Task<Product?> GetWithMaterialRequirementsAsync(int productId);
        Task<IEnumerable<Product>> GetActiveAsync();
    }
}
