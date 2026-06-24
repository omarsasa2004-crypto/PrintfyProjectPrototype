using AutoMapper;
using ElRehabPrinting.API.DTOs.Payments;
using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Mappings
{
    public class PaymentMappingProfile : Profile
    {
        public PaymentMappingProfile()
        {
            // ── CreatePaymentDto → Payment ────────────────────────────────
            CreateMap<CreatePaymentDto, Payment>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.User_Id, o => o.Ignore())  // set by service
                .ForMember(d => d.Payment_Status, o => o.Ignore())  // set to PENDING
                .ForMember(d => d.Paid_At, o => o.Ignore())
                .ForMember(d => d.Failure_Reason, o => o.Ignore())
                .ForMember(d => d.Transaction_Reference, o => o.MapFrom(s => s.TransactionReference))
                .ForMember(d => d.Payment_Method, o => o.MapFrom(s => s.PaymentMethod))
                .ForMember(d => d.Created_At, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.Order, o => o.Ignore());

            // ── Payment → PaymentResponseDto ──────────────────────────────
            CreateMap<Payment, PaymentResponseDto>()
                .ForMember(d => d.OrderId, o => o.MapFrom(s => s.Order_Id))
                .ForMember(d => d.PaymentMethod, o => o.MapFrom(s => s.Payment_Method))
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Payment_Status))
                .ForMember(d => d.TransactionReference, o => o.MapFrom(s => s.Transaction_Reference))
                .ForMember(d => d.PaidAt, o => o.MapFrom(s => s.Paid_At))
                .ForMember(d => d.FailureReason, o => o.MapFrom(s => s.Failure_Reason))
                .ForMember(d => d.CreatedByName, o => o.MapFrom(s =>
                    s.User != null ? s.User.Name : string.Empty))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.Created_At));
        }
    }
}