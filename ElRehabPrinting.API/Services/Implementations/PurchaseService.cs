using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.Payments;
using ElRehabPrinting.API.DTOs.Purchases;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchaseRepository _purchaseRepo;
        private readonly IInventoryRepository _inventoryRepo;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public PurchaseService(IPurchaseRepository purchaseRepo,
            IInventoryRepository inventoryRepo, IMapper mapper, AppDbContext context)
        {
            _purchaseRepo = purchaseRepo;
            _inventoryRepo = inventoryRepo;
            _mapper = mapper;
            _context = context;
        }

        public async Task<IEnumerable<PurchaseResponseDto>> GetAllAsync()
        {
            var purchases = await _context.Purchases
                .AsNoTracking()
                .Include(p => p.RecordedByUser)
                .Include(p => p.InventoryItem)
                .ToListAsync();
            return _mapper.Map<IEnumerable<PurchaseResponseDto>>(purchases);
        }

        public async Task<PurchaseResponseDto> GetByIdAsync(int id)
        {
            var purchase = await _purchaseRepo.GetWithDetailsAsync(id)
                ?? throw new KeyNotFoundException($"Purchase #{id} not found.");
            return _mapper.Map<PurchaseResponseDto>(purchase);
        }

        public async Task<PurchaseResponseDto> CreateAsync(CreatePurchaseDto dto, int recorderId)
        {
            // Fetch tracked (not AsNoTracking) so the increment below persists
            var item = await _context.InventoryItems
                .FirstOrDefaultAsync(i => i.Id == dto.InventoryItemId)
                ?? throw new KeyNotFoundException($"Inventory item #{dto.InventoryItemId} not found.");

            var purchase = _mapper.Map<Purchase>(dto);
            purchase.Total_Cost = dto.QuantityPurchased * dto.UnitCost;
            purchase.Recorder_By = recorderId;
            purchase.Created_At = DateTime.UtcNow;

            // Increment stock AND record purchase in ONE SaveChangesAsync call
            item.Quantity_In_Stock += dto.QuantityPurchased;
            item.Last_Restocked_At = DateTime.UtcNow;
            item.Updated_At = DateTime.UtcNow;

            await _purchaseRepo.AddAsync(purchase);
            await _context.SaveChangesAsync();

            var created = await _purchaseRepo.GetWithDetailsAsync(purchase.Id);
            return _mapper.Map<PurchaseResponseDto>(created!);
        }
    }

    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repo;
        private readonly IOrderRepository _orderRepo;
        private readonly IAuditLogService _auditLog;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public PaymentService(IPaymentRepository repo, IOrderRepository orderRepo,
            IAuditLogService auditLog, IMapper mapper, AppDbContext context)
        {
            _repo = repo;
            _orderRepo = orderRepo;
            _auditLog = auditLog;
            _mapper = mapper;
            _context = context;
        }
       

        public async Task<PaymentResponseDto> GetByIdAsync(int id)
        {
            var payment = await _repo.GetWithDetailsAsync(id)
                ?? throw new KeyNotFoundException($"Payment #{id} not found.");
            return _mapper.Map<PaymentResponseDto>(payment);
        }

        public async Task<PaymentResponseDto?> GetByOrderIdAsync(int orderId)
        {
            var payment = await _repo.GetByOrderIdAsync(orderId);
            return payment is null ? null : _mapper.Map<PaymentResponseDto>(payment);
        }
        public async Task<IEnumerable<PaymentResponseDto>> GetAllAsync()
        {
            var payments = await _context.Payments
                .AsNoTracking()
                .Include(p => p.User)
                .Include(p => p.Order)
                .ToListAsync();
            return _mapper.Map<IEnumerable<PaymentResponseDto>>(payments);
        }

        public async Task<PaymentResponseDto> CreateAsync(CreatePaymentDto dto, int creatorId)
        {
            var orderExists = await _orderRepo.ExistsAsync(o => o.Id == dto.OrderId);
            if (!orderExists)
                throw new KeyNotFoundException($"Order #{dto.OrderId} not found.");

            var duplicate = await _repo.ExistsAsync(p => p.Order_Id == dto.OrderId);
            if (duplicate)
                throw new InvalidOperationException($"A payment already exists for order #{dto.OrderId}.");

            var payment = _mapper.Map<Payment>(dto);
            payment.User_Id = creatorId;
            payment.Payment_Status = "PENDING";
            payment.Created_At = DateTime.UtcNow;

            await _repo.AddAsync(payment);
            await _context.SaveChangesAsync();

            var created = await _repo.GetWithDetailsAsync(payment.Id);
            return _mapper.Map<PaymentResponseDto>(created!);
        }

        public async Task MarkPaidAsync(int paymentId, MarkPaidDto dto, int actorId, string actorRole)
        {
            var payment = await _context.Payments.FindAsync(paymentId)
                ?? throw new KeyNotFoundException($"Payment #{paymentId} not found.");

            if (payment.Payment_Status == "PAID")
                throw new InvalidOperationException("Payment is already marked as PAID.");

            payment.Payment_Status = "PAID";
            payment.Paid_At = DateTime.UtcNow;
            payment.Transaction_Reference = dto.TransactionReference ?? payment.Transaction_Reference;

            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(actorId, actorRole, "MARK_PAID", "Payment", paymentId, "PENDING", "PAID");
        }

        public async Task MarkFailedAsync(int paymentId, MarkFailedDto dto, int actorId, string actorRole)
        {
            var payment = await _context.Payments.FindAsync(paymentId)
                ?? throw new KeyNotFoundException($"Payment #{paymentId} not found.");

            if (payment.Payment_Status == "PAID")
                throw new InvalidOperationException("Cannot mark a PAID payment as failed.");

            payment.Payment_Status = "FAILED";
            payment.Failure_Reason = dto.FailureReason;

            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(actorId, actorRole, "MARK_FAILED", "Payment", paymentId, "PENDING", "FAILED");
        }
    }
}
