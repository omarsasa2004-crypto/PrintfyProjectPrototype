using ElRehabPrinting.API.DTOs.DesignFiles;
using ElRehabPrinting.API.DTOs.Orders;

namespace ElRehabPrinting.API.Services.Interfaces
{
  

    public interface IOrderService
    {
        Task<IEnumerable<OrderSummaryDto>> GetAllAsync(int requesterId, string requesterRole);
        Task<OrderResponseDto> GetByIdAsync(int orderId);
        Task<IEnumerable<OrderSummaryDto>> GetMyOrdersAsync(int userId);
        Task<OrderResponseDto> CreateAsync(CreateOrderDto dto, IFormFile file, int userId);
        Task<OrderResponseDto> UpdateAsync(int orderId, UpdateOrderDto dto, int userId);
        Task ApproveAsync(int orderId, int approverId, string approverRole, string? ipAddress);
        Task RejectAsync(int orderId, int approverId, string approverRole, RejectOrderDto dto, string? ipAddress);
        Task MarkDeliveredAsync(int orderId, int actorId, string actorRole);
    }
}
