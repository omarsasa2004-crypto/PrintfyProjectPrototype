using ElRehabPrinting.API.DTOs.Common;
using ElRehabPrinting.API.DTOs.Payments;
using ElRehabPrinting.API.DTOs.Purchases;
using ElRehabPrinting.API.Helpers;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElRehabPrinting.API.Controllers
{
    [ApiController]
    [Route("api/v1/purchases")]
    [Authorize(Roles = "Admin,Accountant")]
    public class PurchasesController : ControllerBase
    {
        private readonly IPurchaseService _service;
        public PurchasesController(IPurchaseService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<PurchaseResponseDto>>.Success(result));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(ApiResponse<PurchaseResponseDto>.Success(result));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePurchaseDto dto)
        {
            var result = await _service.CreateAsync(dto, User.GetUserId());
            return StatusCode(201, ApiResponse<PurchaseResponseDto>.Success(
                result, "Purchase recorded and stock updated."));
        }
    }

    [ApiController]
    [Route("api/v1/payments")]
    [Authorize(Roles = "Admin,Accountant")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _service;
        public PaymentsController(IPaymentService service) => _service = service;

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(ApiResponse<PaymentResponseDto>.Success(result));
        }

        [HttpGet("order/{orderId:int}")]
        public async Task<IActionResult> GetByOrder(int orderId)
        {
            var result = await _service.GetByOrderIdAsync(orderId);
            return Ok(ApiResponse<PaymentResponseDto?>.Success(result));
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<PaymentResponseDto>>.Success(result));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePaymentDto dto)
        {
            var result = await _service.CreateAsync(dto, User.GetUserId());
            return StatusCode(201, ApiResponse<PaymentResponseDto>.Success(result));
        }

        [HttpPatch("{id:int}/paid")]
        public async Task<IActionResult> MarkPaid(int id, [FromBody] MarkPaidDto dto)
        {
            await _service.MarkPaidAsync(id, dto, User.GetUserId(), User.GetRole());
            return NoContent();
        }

        [HttpPatch("{id:int}/failed")]
        public async Task<IActionResult> MarkFailed(int id, [FromBody] MarkFailedDto dto)
        {
            await _service.MarkFailedAsync(id, dto, User.GetUserId(), User.GetRole());
            return NoContent();
        }
    }
}
