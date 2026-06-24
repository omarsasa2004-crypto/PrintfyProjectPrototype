using ElRehabPrinting.API.DTOs.Products;

namespace ElRehabPrinting.API.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllAsync();
        Task<ProductResponseDto> GetByIdAsync(int id);
        Task<ProductResponseDto> CreateAsync(CreateProductDto dto);
        Task<ProductResponseDto> UpdateAsync(int id, UpdateProductDto dto);
        Task DeactivateAsync(int id);
        Task<PricePreviewResponseDto> GetPricePreviewAsync(PricePreviewRequestDto dto);
        Task SetMaterialRequirementsAsync(int productId, List<ProductMaterialDto> materials);
    }
}

