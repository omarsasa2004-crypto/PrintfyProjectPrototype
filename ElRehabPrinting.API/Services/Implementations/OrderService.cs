using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.Orders;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IPaymentRepository _paymentRepo;
        private readonly IDesignFileService _designFileService;
        private readonly IAuditLogService _auditLog;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public OrderService(IOrderRepository orderRepo, IPaymentRepository paymentRepo,
            IDesignFileService designFileService, IAuditLogService auditLog,
            IMapper mapper, AppDbContext context)
        {
            _orderRepo = orderRepo;
            _paymentRepo = paymentRepo;
            _designFileService = designFileService;
            _auditLog = auditLog;
            _mapper = mapper;
            _context = context;
        }

        public async Task<IEnumerable<OrderSummaryDto>> GetAllAsync(int requesterId, string requesterRole)
        {
            var orders = requesterRole is "Admin" or "Supervisor"
                ? await _orderRepo.GetAllAsync()
                : await _orderRepo.GetByUserIdAsync(requesterId);

            return _mapper.Map<IEnumerable<OrderSummaryDto>>(orders);
        }

        public async Task<OrderResponseDto> GetByIdAsync(int orderId)
        {
            var order = await _orderRepo.GetWithDetailsAsync(orderId)
                ?? throw new KeyNotFoundException($"Order #{orderId} not found.");

            return MapToResponseDto(order);
        }

        public async Task<IEnumerable<OrderSummaryDto>> GetMyOrdersAsync(int userId)
        {
            var orders = await _orderRepo.GetByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<OrderSummaryDto>>(orders);
        }

        public async Task<OrderResponseDto> CreateAsync(CreateOrderDto dto, IFormFile file, int userId)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == dto.ProductId && p.Is_Active)
                ?? throw new KeyNotFoundException($"Product #{dto.ProductId} not found.");

            var selectedOptions = new List<ProductOption>();
            foreach (var optId in dto.SelectedOptionIds ?? new List<int>())
            {
                var opt = await _context.ProductOptions
                    .FirstOrDefaultAsync(po => po.Id == optId
                                            && po.Product_Id == dto.ProductId
                                            && po.Is_Active)
                    ?? throw new KeyNotFoundException($"Product option #{optId} not found.");
                selectedOptions.Add(opt);
            }

            var optionTotal = selectedOptions.Sum(o => o.Price_Modifier);
            var totalPrice = (product.Thumbnail_Price + optionTotal) * dto.Quantity;

            var order = _mapper.Map<Order>(dto);
            order.User_Id = userId;
            order.Order_Status = "PENDING";
            order.Total_Price = totalPrice;
            order.Created_At = DateTime.UtcNow;
            order.Updated_At = DateTime.UtcNow;

            await _orderRepo.AddAsync(order);
            await _orderRepo.SaveChangesAsync();

            foreach (var opt in selectedOptions)
            {
                _context.OrderOptions.Add(new OrderOption
                {
                    Order_Id = order.Id,
                    Option_Id = opt.Id,
                    Option_Name_Snapshot = opt.Option_Name,
                    Option_Modifier_Snapshot = opt.Price_Modifier,
                });
            }

            await _designFileService.UploadAsync(file, order.Id, userId);
            await _orderRepo.SaveChangesAsync();

            var created = await _orderRepo.GetWithDetailsAsync(order.Id);
            return MapToResponseDto(created!);
        }

        public async Task<OrderResponseDto> UpdateAsync(int orderId, UpdateOrderDto dto, int userId)
        {
            var order = await _orderRepo.GetWithDetailsAsync(orderId)
                ?? throw new KeyNotFoundException($"Order #{orderId} not found.");

            if (order.Order_Status != "PENDING")
                throw new InvalidOperationException("Only PENDING orders can be updated.");

            if (order.User_Id != userId)
                throw new UnauthorizedAccessException("You can only update your own orders.");

            order.Notes = dto.Notes;
            order.Updated_At = DateTime.UtcNow;

            if (dto.SelectedOptionIds is not null)
            {
                var product = await _context.Products.FindAsync(order.Product_Id);

                var selectedOptions = new List<ProductOption>();
                foreach (var optId in dto.SelectedOptionIds)
                {
                    var opt = await _context.ProductOptions
                        .FirstOrDefaultAsync(po => po.Id == optId
                                                && po.Product_Id == order.Product_Id
                                                && po.Is_Active)
                        ?? throw new KeyNotFoundException($"Product option #{optId} not found.");
                    selectedOptions.Add(opt);
                }

                var optionTotal = selectedOptions.Sum(o => o.Price_Modifier);
                order.Total_Price = (product!.Thumbnail_Price + optionTotal) * order.Quantity;

                var oldOptions = _context.OrderOptions.Where(oo => oo.Order_Id == orderId);
                _context.OrderOptions.RemoveRange(oldOptions);

                foreach (var opt in selectedOptions)
                {
                    _context.OrderOptions.Add(new OrderOption
                    {
                        Order_Id = order.Id,
                        Option_Id = opt.Id,
                        Option_Name_Snapshot = opt.Option_Name,
                        Option_Modifier_Snapshot = opt.Price_Modifier,
                    });
                }
            }

            _orderRepo.Update(order);
            await _orderRepo.SaveChangesAsync();

            var updated = await _orderRepo.GetWithDetailsAsync(orderId);
            return MapToResponseDto(updated!);
        }

        public async Task ApproveAsync(int orderId, int approverId, string approverRole, string? ipAddress)
        {
            var order = await _orderRepo.GetByIdAsync(orderId)
                ?? throw new KeyNotFoundException($"Order #{orderId} not found.");

            if (order.Order_Status != "PENDING")
                throw new InvalidOperationException("Only PENDING orders can be approved.");

            order.Order_Status = "APPROVED";
            order.Approved_By = approverId;
            order.Approved_At = DateTime.UtcNow;
            order.Updated_At = DateTime.UtcNow;

            _orderRepo.Update(order);
            await _orderRepo.SaveChangesAsync();

            await _auditLog.LogAsync(approverId, approverRole, "APPROVE",
                "Order", orderId, "PENDING", "APPROVED", ipAddress);
        }

        public async Task RejectAsync(int orderId, int approverId, string approverRole,
            RejectOrderDto dto, string? ipAddress)
        {
            var order = await _orderRepo.GetByIdAsync(orderId)
                ?? throw new KeyNotFoundException($"Order #{orderId} not found.");

            if (order.Order_Status != "PENDING")
                throw new InvalidOperationException("Only PENDING orders can be rejected.");

            order.Order_Status = "REJECTED";
            order.Rejection_Reason = dto.RejectionReason;
            order.Updated_At = DateTime.UtcNow;

            _orderRepo.Update(order);
            await _orderRepo.SaveChangesAsync();

            await _auditLog.LogAsync(approverId, approverRole, "REJECT",
                "Order", orderId, "PENDING", "REJECTED", ipAddress);
        }

        public async Task MarkDeliveredAsync(int orderId, int actorId, string actorRole)
        {
            var order = await _orderRepo.GetByIdAsync(orderId)
                ?? throw new KeyNotFoundException($"Order #{orderId} not found.");

            if (order.Order_Status != "COMPLETED")
                throw new InvalidOperationException("Only COMPLETED orders can be marked as delivered.");

            var payment = await _paymentRepo.GetByOrderIdAsync(orderId);
            if (payment is null || payment.Payment_Status != "PAID")
                throw new InvalidOperationException("Payment must be PAID before marking order as delivered.");

            order.Order_Status = "DELIVERED";
            order.Updated_At = DateTime.UtcNow;

            _orderRepo.Update(order);
            await _orderRepo.SaveChangesAsync();

            await _auditLog.LogAsync(actorId, actorRole, "DELIVER", "Order", orderId, "COMPLETED", "DELIVERED");
        }

        private OrderResponseDto MapToResponseDto(Order order)
        {
            var dto = _mapper.Map<OrderResponseDto>(order);
            if (order.Payment is not null)
                dto.Payment = _mapper.Map<DTOs.Payments.PaymentResponseDto>(order.Payment);
            if (order.ProductionJob is not null)
                dto.ProductionJob = _mapper.Map<DTOs.ProductionJobs.ProductionJobSummaryDto>(order.ProductionJob);
            return dto;
        }

    
    }
}
