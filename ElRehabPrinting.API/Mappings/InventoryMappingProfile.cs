using AutoMapper;
using ElRehabPrinting.API.DTOs.Inventory;
using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Mappings
{
    public class InventoryMappingProfile : Profile
    {
        public InventoryMappingProfile()
        {
            // ── CreateInventoryItemDto → InventoryItem ────────────────────
            CreateMap<CreateInventoryItemDto, InventoryItem>()
                .ForMember(d => d.Id,                   o => o.Ignore())
                .ForMember(d => d.Last_Restocked_At,    o => o.Ignore())
                .ForMember(d => d.Created_At,           o => o.Ignore())
                .ForMember(d => d.Updated_At,           o => o.Ignore())
                .ForMember(d => d.MaterialRequirements, o => o.Ignore())
                .ForMember(d => d.Purchases,            o => o.Ignore())
                .ForMember(d => d.Quantity_In_Stock,    o => o.MapFrom(s => s.QuantityInStock))
                .ForMember(d => d.Reorder_Threshold,    o => o.MapFrom(s => s.ReorderThreshold))
                .ForMember(d => d.Unit_Cost,            o => o.MapFrom(s => s.UnitCost))
                .ForMember(d => d.Supplier_Name,        o => o.MapFrom(s => s.SupplierName));

            // ── InventoryItem → InventoryItemResponseDto ──────────────────
            // IsLowStock is NOT mapped here — computed in service before mapping
            CreateMap<InventoryItem, InventoryItemResponseDto>()
                .ForMember(d => d.QuantityInStock,   o => o.MapFrom(s => s.Quantity_In_Stock))
                .ForMember(d => d.ReorderThreshold,  o => o.MapFrom(s => s.Reorder_Threshold))
                .ForMember(d => d.UnitCost,          o => o.MapFrom(s => s.Unit_Cost))
                .ForMember(d => d.SupplierName,      o => o.MapFrom(s => s.Supplier_Name))
                .ForMember(d => d.LastRestockedAt,   o => o.MapFrom(s => s.Last_Restocked_At))
                .ForMember(d => d.IsLowStock,        o => o.Ignore());  // set in service

            // ── InventoryItem → LowStockAlertDto ─────────────────────────
            // Deficit is NOT mapped here — computed in service
            CreateMap<InventoryItem, LowStockAlertDto>()
                .ForMember(d => d.QuantityInStock,  o => o.MapFrom(s => s.Quantity_In_Stock))
                .ForMember(d => d.ReorderThreshold, o => o.MapFrom(s => s.Reorder_Threshold))
                .ForMember(d => d.Deficit,          o => o.Ignore());   // set in service
        }
    }
}
