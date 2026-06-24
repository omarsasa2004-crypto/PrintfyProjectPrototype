using AutoMapper;
using ElRehabPrinting.API.DTOs.Purchases;
using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Mappings
{
    public class PurchaseMappingProfile : Profile
    {
        public PurchaseMappingProfile()
        {
            // ── CreatePurchaseDto → Purchase ──────────────────────────────
            CreateMap<CreatePurchaseDto, Purchase>()
                .ForMember(d => d.Id,                  o => o.Ignore())
                .ForMember(d => d.Total_Cost,          o => o.Ignore())    // computed: Qty * UnitCost
                .ForMember(d => d.Recorder_By,         o => o.Ignore())    // set by service
                .ForMember(d => d.Created_At,          o => o.Ignore())
                .ForMember(d => d.RecordedByUser,      o => o.Ignore())
                .ForMember(d => d.InventoryItem,       o => o.Ignore())
                .ForMember(d => d.Inventory_Item_Id,   o => o.MapFrom(s => s.InventoryItemId))
                .ForMember(d => d.Quantity_Purchased,  o => o.MapFrom(s => s.QuantityPurchased))
                .ForMember(d => d.Unit_Cost,           o => o.MapFrom(s => s.UnitCost))
                .ForMember(d => d.Supplier_Name,       o => o.MapFrom(s => s.SupplierName))
                .ForMember(d => d.Purchased_Date,      o => o.MapFrom(s => s.PurchasedDate))
                .ForMember(d => d.Invoice_Number,      o => o.MapFrom(s => s.InvoiceNumber));

            // ── Purchase → PurchaseResponseDto ────────────────────────────
            CreateMap<Purchase, PurchaseResponseDto>()
                .ForMember(d => d.InventoryItemId,  o => o.MapFrom(s => s.Inventory_Item_Id))
                .ForMember(d => d.QuantityPurchased,  o => o.MapFrom(s => s.Quantity_Purchased))
                .ForMember(d => d.UnitCost,           o => o.MapFrom(s => s.Unit_Cost))
                .ForMember(d => d.TotalCost,          o => o.MapFrom(s => s.Total_Cost))
                .ForMember(d => d.SupplierName,       o => o.MapFrom(s => s.Supplier_Name))
                .ForMember(d => d.PurchasedDate, o => o.MapFrom(s => s.Purchased_Date)).ForMember(d => d.InvoiceNumber,      o => o.MapFrom(s => s.Invoice_Number))
                .ForMember(d => d.RecordedByName,     o => o.MapFrom(s =>
                    s.RecordedByUser != null ? s.RecordedByUser.Name : string.Empty))
                .ForMember(d => d.CreatedAt,          o => o.MapFrom(s => s.Created_At));
        }
    }
}
