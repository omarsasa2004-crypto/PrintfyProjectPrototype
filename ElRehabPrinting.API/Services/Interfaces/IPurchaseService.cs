using ElRehabPrinting.API.DTOs.Payments;
using ElRehabPrinting.API.DTOs.Purchases;

namespace ElRehabPrinting.API.Services.Interfaces
{
    public interface IPurchaseService
    {
        Task<IEnumerable<PurchaseResponseDto>> GetAllAsync();
        Task<PurchaseResponseDto> GetByIdAsync(int id);
        Task<PurchaseResponseDto> CreateAsync(CreatePurchaseDto dto, int recorderId);
    }

    public interface IPaymentService
    {
        Task<PaymentResponseDto> GetByIdAsync(int id);
        Task<PaymentResponseDto?> GetByOrderIdAsync(int orderId);
        Task<IEnumerable<PaymentResponseDto>> GetAllAsync();
        Task<PaymentResponseDto> CreateAsync(CreatePaymentDto dto, int creatorId);
        Task MarkPaidAsync(int paymentId, MarkPaidDto dto, int actorId, string actorRole);
        Task MarkFailedAsync(int paymentId, MarkFailedDto dto, int actorId, string actorRole);


    }
}
