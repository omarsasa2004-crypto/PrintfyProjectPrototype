using ElRehabPrinting.API.DTOs.Common;
using ElRehabPrinting.API.DTOs.Orders;
using ElRehabPrinting.API.Helpers;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElRehabPrinting.API.Controllers
{
    [ApiController]
    [Route("api/v1/orders")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService) => _orderService = orderService;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _orderService.GetAllAsync(User.GetUserId(), User.GetRole());
            return Ok(ApiResponse<IEnumerable<OrderSummaryDto>>.Success(result));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _orderService.GetByIdAsync(id);
            return Ok(ApiResponse<OrderResponseDto>.Success(result));
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders()
        {
            var result = await _orderService.GetMyOrdersAsync(User.GetUserId());
            return Ok(ApiResponse<IEnumerable<OrderSummaryDto>>.Success(result));
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] CreateOrderDto dto, IFormFile file)
        {
            var result = await _orderService.CreateAsync(dto, file, User.GetUserId());
            return StatusCode(201, ApiResponse<OrderResponseDto>.Success(result, "Order created."));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDto dto)
        {
            var result = await _orderService.UpdateAsync(id, dto, User.GetUserId());
            return Ok(ApiResponse<OrderResponseDto>.Success(result));
        }

        [HttpPatch("{id:int}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _orderService.ApproveAsync(id, User.GetUserId(), User.GetRole(), ip);
            return NoContent();
        }

        [HttpPatch("{id:int}/reject")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(int id, [FromBody] RejectOrderDto dto)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _orderService.RejectAsync(id, User.GetUserId(), User.GetRole(), dto, ip);
            return NoContent();
        }

        [HttpPatch("{id:int}/deliver")]
        [Authorize(Roles = "Admin,Accountant")]
        public async Task<IActionResult> MarkDelivered(int id)
        {
            await _orderService.MarkDeliveredAsync(id, User.GetUserId(), User.GetRole());
            return NoContent();
        }
    }
}
