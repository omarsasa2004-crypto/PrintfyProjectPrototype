using ElRehabPrinting.API.DTOs.Common;
using ElRehabPrinting.API.DTOs.Inventory;
using ElRehabPrinting.API.DTOs.ProductionJobs;
using ElRehabPrinting.API.Helpers;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElRehabPrinting.API.Controllers
{
    [ApiController]
    [Route("api/v1/inventory")]
    [Authorize]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _service;
        public InventoryController(IInventoryService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<InventoryItemResponseDto>>.Success(result));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(ApiResponse<InventoryItemResponseDto>.Success(result));
        }

        [HttpGet("low-stock")]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> GetLowStock()
        {
            var result = await _service.GetLowStockAsync();
            return Ok(ApiResponse<IEnumerable<LowStockAlertDto>>.Success(result));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateInventoryItemDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return StatusCode(201, ApiResponse<InventoryItemResponseDto>.Success(result));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateInventoryItemDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return Ok(ApiResponse<InventoryItemResponseDto>.Success(result));
        }
    }

    [ApiController]
    [Route("api/v1/production-jobs")]
    [Authorize]
    public class ProductionJobsController : ControllerBase
    {
        private readonly IProductionJobService _service;
        public ProductionJobsController(IProductionJobService service) => _service = service;

        [HttpGet]
        [Authorize(Roles = "Admin,Supervisor,Worker")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync(User.GetUserId(), User.GetRole());
            return Ok(ApiResponse<IEnumerable<ProductionJobSummaryDto>>.Success(result));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(ApiResponse<ProductionJobResponseDto>.Success(result));
        }

        [HttpGet("my")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> GetMyJobs()
        {
            var result = await _service.GetMyJobsAsync(User.GetUserId());
            return Ok(ApiResponse<IEnumerable<ProductionJobSummaryDto>>.Success(result));
        }

        [HttpGet("stock-check/{orderId:int}")]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> CheckStock(int orderId)
        {
            var result = await _service.CheckStockAsync(orderId);
            return Ok(ApiResponse<StockCheckResultDto>.Success(result));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> Create([FromBody] CreateProductionJobDto dto)
        {
            var result = await _service.CreateAsync(dto, User.GetUserId());
            return StatusCode(201, ApiResponse<ProductionJobResponseDto>.Success(result));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductionJobDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return Ok(ApiResponse<ProductionJobResponseDto>.Success(result));
        }

        [HttpPatch("{id:int}/start")]
        [Authorize(Roles = "Admin,Supervisor,Worker")]
        public async Task<IActionResult> Start(int id)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _service.StartJobAsync(id, User.GetUserId(), User.GetRole(), ip);
            return NoContent();
        }

        [HttpPatch("{id:int}/finish")]
        [Authorize(Roles = "Admin,Supervisor,Worker")]
        public async Task<IActionResult> Finish(int id)
        {
            await _service.FinishJobAsync(id, User.GetUserId(), User.GetRole());
            return NoContent();
        }
    }
}
