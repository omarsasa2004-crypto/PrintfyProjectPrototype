using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.Inventory;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _repo;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public InventoryService(IInventoryRepository repo, IMapper mapper, AppDbContext context)
        {
            _repo = repo;
            _mapper = mapper;
            _context = context;
        }

        public async Task<IEnumerable<InventoryItemResponseDto>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            var itemList = items.ToList();
            var dtos = _mapper.Map<List<InventoryItemResponseDto>>(itemList);

            for (int i = 0; i < dtos.Count; i++)
                dtos[i].IsLowStock = itemList[i].Quantity_In_Stock < itemList[i].Reorder_Threshold;

            return dtos;
        }

        public async Task<InventoryItemResponseDto> GetByIdAsync(int id)
        {
            var item = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Inventory item #{id} not found.");

            var dto = _mapper.Map<InventoryItemResponseDto>(item);
            dto.IsLowStock = item.Quantity_In_Stock < item.Reorder_Threshold;
            return dto;
        }

        public async Task<IEnumerable<LowStockAlertDto>> GetLowStockAsync()
        {
            var items = await _repo.GetLowStockItemsAsync();
            var itemList = items.ToList();
            var dtos = _mapper.Map<List<LowStockAlertDto>>(itemList);

            for (int i = 0; i < dtos.Count; i++)
                dtos[i].Deficit = itemList[i].Reorder_Threshold - itemList[i].Quantity_In_Stock;

            return dtos;
        }

        public async Task<InventoryItemResponseDto> CreateAsync(CreateInventoryItemDto dto)
        {
            var existing = await _repo.GetByNameAsync(dto.Name);
            if (existing is not null)
                throw new ArgumentException($"An inventory item named '{dto.Name}' already exists.");

            var item = _mapper.Map<InventoryItem>(dto);
            item.Created_At = DateTime.UtcNow;
            item.Updated_At = DateTime.UtcNow;

            await _repo.AddAsync(item);
            await _repo.SaveChangesAsync();

            var result = _mapper.Map<InventoryItemResponseDto>(item);
            result.IsLowStock = item.Quantity_In_Stock < item.Reorder_Threshold;
            return result;
        }

        public async Task<InventoryItemResponseDto> UpdateAsync(int id, UpdateInventoryItemDto dto)
        {
            var item = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Inventory item #{id} not found.");

            // Quantity_In_Stock NEVER updated here — only via PurchaseService
            // (restock) and ProductionJobService (deduct).
            item.Name = dto.Name;
            item.Unit = dto.Unit;
            item.Reorder_Threshold = dto.ReorderThreshold;
            item.Unit_Cost = dto.UnitCost;
            item.Supplier_Name = dto.SupplierName;
            item.Updated_At = DateTime.UtcNow;

            _repo.Update(item);
            await _repo.SaveChangesAsync();

            var result = _mapper.Map<InventoryItemResponseDto>(item);
            result.IsLowStock = item.Quantity_In_Stock < item.Reorder_Threshold;
            return result;
        }
    }
}
