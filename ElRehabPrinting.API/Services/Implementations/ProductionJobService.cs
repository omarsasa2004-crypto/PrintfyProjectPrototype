using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.ProductionJobs;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class ProductionJobService : IProductionJobService
    {
        private readonly IProductionJobRepository _jobRepo;
        private readonly IOrderRepository _orderRepo;
        private readonly IInventoryRepository _inventoryRepo;
        private readonly IAuditLogService _auditLog;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public ProductionJobService(IProductionJobRepository jobRepo, IOrderRepository orderRepo,
            IInventoryRepository inventoryRepo, IAuditLogService auditLog,
            IMapper mapper, AppDbContext context)
        {
            _jobRepo = jobRepo;
            _orderRepo = orderRepo;
            _inventoryRepo = inventoryRepo;
            _auditLog = auditLog;
            _mapper = mapper;
            _context = context;
        }

        public async Task<IEnumerable<ProductionJobSummaryDto>> GetAllAsync(int requesterId, string requesterRole)
        {
            var jobs = requesterRole == "Worker"
                ? await _jobRepo.GetByWorkerAsync(requesterId)
                : await _jobRepo.GetAllAsync();

            return _mapper.Map<IEnumerable<ProductionJobSummaryDto>>(jobs);
        }

        public async Task<ProductionJobResponseDto> GetByIdAsync(int jobId)
        {
            var job = await _jobRepo.GetWithDetailsAsync(jobId)
                ?? throw new KeyNotFoundException($"Production job #{jobId} not found.");
            return _mapper.Map<ProductionJobResponseDto>(job);
        }

        public async Task<IEnumerable<ProductionJobSummaryDto>> GetMyJobsAsync(int workerId)
        {
            var jobs = await _jobRepo.GetByWorkerAsync(workerId);
            return _mapper.Map<IEnumerable<ProductionJobSummaryDto>>(jobs);
        }

        public async Task<StockCheckResultDto> CheckStockAsync(int orderId)
        {
            var order = await _orderRepo.GetWithDetailsAsync(orderId)
                ?? throw new KeyNotFoundException($"Order #{orderId} not found.");

            var materials = await _context.ProductMaterialRequirements
                .Include(pmr => pmr.InventoryItem)
                .Where(pmr => pmr.Product_Id == order.Product_Id)
                .ToListAsync();

            var items = new List<StockCheckItemDto>();
            var allEnough = true;

            foreach (var mat in materials)
            {
                var required = mat.Quantity_Per_Unit * order.Quantity;
                var available = mat.InventoryItem.Quantity_In_Stock;
                var isEnough = available >= required;
                if (!isEnough) allEnough = false;

                items.Add(new StockCheckItemDto
                {
                    InventoryItemId = mat.Inventory_Item_Id,
                    ItemName = mat.InventoryItem.Name,
                    Required = required,
                    Available = available,
                    IsEnough = isEnough,
                });
            }

            return new StockCheckResultDto { IsAvailable = allEnough, Items = items };
        }

        public async Task<ProductionJobResponseDto> CreateAsync(CreateProductionJobDto dto, int supervisorId)
        {
            var order = await _orderRepo.GetByIdAsync(dto.OrderId)
                ?? throw new KeyNotFoundException($"Order #{dto.OrderId} not found.");

            if (order.Order_Status != "APPROVED")
                throw new InvalidOperationException("A production job can only be created for an APPROVED order.");

            if (await _jobRepo.GetByOrderIdAsync(dto.OrderId) is not null)
                throw new InvalidOperationException($"A production job already exists for order #{dto.OrderId}.");

            var job = _mapper.Map<ProductionJob>(dto);
            job.Created_By_Supervisor_Id = supervisorId;
            job.Production_Status = "PENDING";
            job.Created_At = DateTime.UtcNow;
            job.Updated_At = DateTime.UtcNow;

            await _jobRepo.AddAsync(job);
            await _jobRepo.SaveChangesAsync();

            var created = await _jobRepo.GetWithDetailsAsync(job.Id);
            return _mapper.Map<ProductionJobResponseDto>(created!);
        }

        public async Task StartJobAsync(int jobId, int actorId, string actorRole, string? ipAddress)
        {
            // RepeatableRead — stock check AND deduction must happen in the
            // same transaction to prevent race conditions between concurrent
            // job starts competing for the same inventory.
            await using var tx = await _context.Database
                .BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);
            try
            {
                var job = await _context.ProductionJobs
                    .Include(j => j.Order)
                    .FirstOrDefaultAsync(j => j.Id == jobId)
                    ?? throw new KeyNotFoundException($"Production job #{jobId} not found.");

                if (job.Production_Status != "PENDING")
                    throw new InvalidOperationException("Job must be PENDING to start.");

                if (job.Order.Order_Status != "APPROVED")
                    throw new InvalidOperationException("Order must be APPROVED to start production.");

                var materials = await _context.ProductMaterialRequirements
                    .Where(pmr => pmr.Product_Id == job.Order.Product_Id)
                    .ToListAsync();

                // Validate ALL stock before deducting ANY
                foreach (var mat in materials)
                {
                    var required = mat.Quantity_Per_Unit * job.Order.Quantity;
                    var stockItem = await _context.InventoryItems
                        .FirstOrDefaultAsync(i => i.Id == mat.Inventory_Item_Id)
                        ?? throw new KeyNotFoundException($"Inventory item #{mat.Inventory_Item_Id} not found.");

                    if (stockItem.Quantity_In_Stock < required)
                        throw new InvalidOperationException(
                            $"Insufficient stock for '{stockItem.Name}'. " +
                            $"Required: {required}, Available: {stockItem.Quantity_In_Stock}.");
                }

                // Deduct all — safe because every item passed validation above
                foreach (var mat in materials)
                {
                    var stockItem = await _context.InventoryItems.FirstAsync(i => i.Id == mat.Inventory_Item_Id);
                    stockItem.Quantity_In_Stock -= mat.Quantity_Per_Unit * job.Order.Quantity;
                    stockItem.Updated_At = DateTime.UtcNow;
                }

                job.Production_Status = "PRINTING";
                job.Started_At = DateTime.UtcNow;
                job.Updated_At = DateTime.UtcNow;
                job.Order.Order_Status = "IN_PRODUCTION";
                job.Order.Updated_At = DateTime.UtcNow;

                await _jobRepo.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }

            // Outside the transaction — a logging failure must not roll back the job
            await _auditLog.LogAsync(actorId, actorRole, "START_JOB",
                "ProductionJob", jobId, "PENDING", "PRINTING", ipAddress);
        }

        public async Task FinishJobAsync(int jobId, int actorId, string actorRole)
        {
            var job = await _context.ProductionJobs
                .Include(j => j.Order)
                .FirstOrDefaultAsync(j => j.Id == jobId)
                ?? throw new KeyNotFoundException($"Production job #{jobId} not found.");

            if (job.Production_Status != "PRINTING")
                throw new InvalidOperationException("Only a PRINTING job can be finished.");

            job.Production_Status = "FINISHED";
            job.Finished_At = DateTime.UtcNow;
            job.Updated_At = DateTime.UtcNow;
            job.Order.Order_Status = "COMPLETED";
            job.Order.Updated_At = DateTime.UtcNow;

            await _jobRepo.SaveChangesAsync();

            await _auditLog.LogAsync(actorId, actorRole, "FINISH_JOB",
                "ProductionJob", jobId, "PRINTING", "FINISHED");
        }

        public async Task<ProductionJobResponseDto> UpdateAsync(int jobId, UpdateProductionJobDto dto)
        {
            var job = await _jobRepo.GetByIdAsync(jobId)
                ?? throw new KeyNotFoundException($"Production job #{jobId} not found.");

            if (job.Production_Status != "PENDING")
                throw new InvalidOperationException("Only PENDING jobs can be updated.");

            job.Assigned_Worker_Id = dto.AssignedWorkerId;
            job.Estimated_Completion = dto.EstimatedCompletion;
            job.Worker_Notes = dto.WorkerNotes;
            job.Updated_At = DateTime.UtcNow;

            _jobRepo.Update(job);
            await _jobRepo.SaveChangesAsync();

            var updated = await _jobRepo.GetWithDetailsAsync(jobId);
            return _mapper.Map<ProductionJobResponseDto>(updated!);
        }
    }
}
