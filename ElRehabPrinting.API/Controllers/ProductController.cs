using ElRehabPrinting.API.DTOs.Common;
using ElRehabPrinting.API.DTOs.Products;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElRehabPrinting.API.Controllers
{
    [ApiController]
    [Route("api/v1/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IProductOptionService _optionService;

        public ProductsController(IProductService productService, IProductOptionService optionService)
        {
            _productService = productService;
            _optionService = optionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _productService.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<ProductResponseDto>>.Success(result));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _productService.GetByIdAsync(id);
            return Ok(ApiResponse<ProductResponseDto>.Success(result));
        }

        [HttpGet("price-preview")]
        public async Task<IActionResult> PricePreview([FromQuery] PricePreviewRequestDto dto)
        {
            var result = await _productService.GetPricePreviewAsync(dto);
            return Ok(ApiResponse<PricePreviewResponseDto>.Success(result));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            var result = await _productService.CreateAsync(dto);
            return StatusCode(201, ApiResponse<ProductResponseDto>.Success(result, "Product created."));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
        {
            var result = await _productService.UpdateAsync(id, dto);
            return Ok(ApiResponse<ProductResponseDto>.Success(result));
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Deactivate(int id)
        {
            await _productService.DeactivateAsync(id);
            return NoContent();
        }

        [HttpPut("{id:int}/materials")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetMaterials(int id, [FromBody] List<ProductMaterialDto> materials)
        {
            await _productService.SetMaterialRequirementsAsync(id, materials);
            return NoContent();
        }

        [HttpGet("{id:int}/options")]
        public async Task<IActionResult> GetOptions(int id)
        {
            var result = await _optionService.GetByProductAsync(id);
            return Ok(ApiResponse<IEnumerable<ProductOptionDto>>.Success(result));
        }

        [HttpPost("{id:int}/options")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateOption(int id, [FromBody] CreateProductOptionDto dto)
        {
            var result = await _optionService.CreateAsync(id, dto);
            return StatusCode(201, ApiResponse<ProductOptionDto>.Success(result));
        }

        [HttpPut("{id:int}/options/{optionId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateOption(int id, int optionId, [FromBody] UpdateProductOptionDto dto)
        {
            var result = await _optionService.UpdateAsync(optionId, dto);
            return Ok(ApiResponse<ProductOptionDto>.Success(result));
        }

        [HttpDelete("{id:int}/options/{optionId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeactivateOption(int id, int optionId)
        {
            await _optionService.DeactivateAsync(optionId);
            return NoContent();
        }
    }
}