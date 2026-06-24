using ElRehabPrinting.API.DTOs.Products;

namespace ElRehabPrinting.API.Services.Interfaces
{
    public interface IProductOptionService
    {
        Task<IEnumerable<ProductOptionDto>> GetByProductAsync(int productId);
        Task<ProductOptionDto> CreateAsync(int productId, CreateProductOptionDto dto);
        Task<ProductOptionDto> UpdateAsync(int optionId, UpdateProductOptionDto dto);
        Task DeactivateAsync(int optionId);
    }
}
