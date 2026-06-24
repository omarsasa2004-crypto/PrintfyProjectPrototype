using ElRehabPrinting.API.DTOs.Inventory;

namespace ElRehabPrinting.API.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<IEnumerable<InventoryItemResponseDto>> GetAllAsync();
        Task<InventoryItemResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<LowStockAlertDto>> GetLowStockAsync();
        Task<InventoryItemResponseDto> CreateAsync(CreateInventoryItemDto dto);
        Task<InventoryItemResponseDto> UpdateAsync(int id, UpdateInventoryItemDto dto);

    }
}
