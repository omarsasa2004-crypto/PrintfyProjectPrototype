using AutoMapper;
using ElRehabPrinting.API.DTOs.Orders;
using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Mappings
{
    public class OrderMappingProfile:Profile
    {
        public OrderMappingProfile() 
        {
            CreateMap<CreateOrderDto, Order>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Order_Status, o => o.Ignore())
                .ForMember(d => d.Total_Price, o => o.Ignore())
                .ForMember(d => d.Approved_By, o => o.Ignore())
                .ForMember(d => d.Approved_At, o => o.Ignore())
                .ForMember(d => d.Created_At, o => o.Ignore())
                .ForMember(d => d.Updated_At, o => o.Ignore());

            CreateMap<Order, OrderResponseDto>()
                 .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
                 .ForMember(d => d.Status, o => o.MapFrom(s => s.Order_Status))
                 .ForMember(d => d.RejectionReason,o => o.MapFrom(s => s.Rejection_Reason))
                 .ForMember(d => d.ApprovedByName, o => o.MapFrom(s => s.Approver != null ?
                s.Approver.Name : null))
                 .ForMember(d => d.ApprovedAt, o => o.MapFrom(s => s.Approved_At))
                 .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.Created_At))
                 .ForMember(d => d.Options, o => o.MapFrom(s => s.OrderOptions));

            CreateMap<Order, OrderSummaryDto>()
    .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
    .ForMember(d => d.Status, o => o.MapFrom(s => s.Order_Status))
    .ForMember(d => d.TotalPrice, o => o.MapFrom(s => s.Total_Price))
    .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.Created_At));


            CreateMap<OrderOption, OrderOptionResponseDto>()
                .ForMember(d => d.OptionName, o => o.MapFrom(s => s.Option_Name_Snapshot))
                .ForMember(d => d.PriceModifier, o => o.MapFrom(s => s.Option_Modifier_Snapshot));


        }
    }
}
