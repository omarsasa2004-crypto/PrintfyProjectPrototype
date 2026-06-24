using ElRehabPrinting.API.DTOs.Common;
using ElRehabPrinting.API.DTOs.DesignFiles;
using ElRehabPrinting.API.Helpers;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElRehabPrinting.API.Controllers
{
    [ApiController]
    [Route("api/v1/design-files")]
    [Authorize]
    public class DesignFilesController : ControllerBase
    {
        private readonly IDesignFileService _service;
        public DesignFilesController(IDesignFileService service) => _service = service;

        [HttpGet("order/{orderId:int}")]
        public async Task<IActionResult> GetByOrder(int orderId)
        {
            var result = await _service.GetByOrderIdAsync(orderId);
            return Ok(ApiResponse<DesignFileResponseDto?>.Success(result));
        }

        [HttpGet("{id:int}/download")]
        public async Task<IActionResult> Download(int id)
        {
            var (stream, mime, fileName) = await _service.DownloadAsync(id);
            return File(stream, mime, fileName);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] DesignFileUploadDto dto, int orderId)
        {
            var result = await _service.UploadAsync(dto.File, orderId, User.GetUserId());
            return StatusCode(201, ApiResponse<DesignFileResponseDto>.Success(result));
        }

        [HttpPut("order/{orderId:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Replace(int orderId, [FromForm] DesignFileUploadDto dto)
        {
            var result = await _service.ReplaceAsync(orderId, dto.File, User.GetUserId());
            return Ok(ApiResponse<DesignFileResponseDto>.Success(result));
        }
    }
}
