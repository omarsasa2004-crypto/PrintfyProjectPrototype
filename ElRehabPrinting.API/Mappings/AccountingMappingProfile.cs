using AutoMapper;
using ElRehabPrinting.API.DTOs.Accounting;
using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Mappings
{
    public class AccountingMappingProfile : Profile
    {
        public AccountingMappingProfile()
        {
            // Read-only — no inbound mapping
            // ── Payment → IncomeEntryDto ──────────────────────────────────
            CreateMap<Payment, IncomeEntryDto>()
                .ForMember(d => d.OrderId,       o => o.MapFrom(s => s.Order_Id))
                .ForMember(d => d.PaymentMethod, o => o.MapFrom(s => s.Payment_Method))
                .ForMember(d => d.PaidAt,        o => o.MapFrom(s => s.Paid_At));

            // ── Purchase → ExpenseEntryDto ────────────────────────────────
            CreateMap<Purchase, ExpenseEntryDto>()
                .ForMember(d => d.PurchaseId,         o => o.MapFrom(s => s.Id))
                .ForMember(d => d.InventoryItemName,  o => o.MapFrom(s =>
                    s.InventoryItem != null ? s.InventoryItem.Name : string.Empty))
                .ForMember(d => d.TotalCost,          o => o.MapFrom(s => s.Total_Cost))
                .ForMember(d => d.PurchasedDate,      o => o.MapFrom(s =>
                    DateOnly.FromDateTime(s.Purchased_Date)))
                .ForMember(d => d.InvoiceNumber,      o => o.MapFrom(s => s.Invoice_Number));
        }
    }
}
