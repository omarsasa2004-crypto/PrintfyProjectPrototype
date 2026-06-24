using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.Products;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;
        private readonly IInventoryRepository _inventoryRepo;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public ProductService(IProductRepository productRepo,
            IInventoryRepository inventoryRepo, IMapper mapper, AppDbContext context)
        {
            _productRepo   = productRepo;
            _inventoryRepo = inventoryRepo;
            _mapper        = mapper;
            _context       = context;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var products = await _productRepo.GetActiveAsync();
            var dtos     = _mapper.Map<IEnumerable<ProductResponseDto>>(products).ToList();

            for (int i = 0; i < dtos.Count; i++)
            {
                var opts = await _context.ProductOptions
                    .Where(po => po.Product_Id == dtos[i].Id && po.Is_Active)
                    .ToListAsync();
                dtos[i].Options = _mapper.Map<List<ProductOptionDto>>(opts);
            }

            return dtos;
        }

        public async Task<ProductResponseDto> GetByIdAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Product #{id} not found.");

            var dto  = _mapper.Map<ProductResponseDto>(product);
            var opts = await _context.ProductOptions
                .Where(po => po.Product_Id == id && po.Is_Active)
                .ToListAsync();
            dto.Options = _mapper.Map<List<ProductOptionDto>>(opts);

            return dto;
        }

        public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            product.Is_Active  = true;
            product.Created_At = DateTime.UtcNow;
            product.Updated_At = DateTime.UtcNow;

            await _productRepo.AddAsync(product);
            await _context.SaveChangesAsync();

            return _mapper.Map<ProductResponseDto>(product);
        }

        public async Task<ProductResponseDto> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _productRepo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Product #{id} not found.");

            product.Name            = dto.Name;
            product.Description     = dto.Description;
            product.Thumbnail_Price = dto.Thumbnail_Price;
            product.Updated_At      = DateTime.UtcNow;

            _productRepo.Update(product);
            await _context.SaveChangesAsync();

            return _mapper.Map<ProductResponseDto>(product);
        }

        public async Task DeactivateAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Product #{id} not found.");

            product.Is_Active  = false;
            product.Updated_At = DateTime.UtcNow;

            _productRepo.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task<PricePreviewResponseDto> GetPricePreviewAsync(PricePreviewRequestDto dto)
        {
            var product = await _productRepo.GetByIdAsync(dto.ProductId)
                ?? throw new KeyNotFoundException($"Product #{dto.ProductId} not found.");

            var selectedOptions = new List<ProductOption>();

            foreach (var optId in dto.SelectedOptionIds)
            {
                var opt = await _context.ProductOptions
                    .FirstOrDefaultAsync(po => po.Id == optId
                                            && po.Product_Id == dto.ProductId
                                            && po.Is_Active)
                    ?? throw new KeyNotFoundException($"Option #{optId} not found for this product.");
                selectedOptions.Add(opt);
            }

            var optionTotal = selectedOptions.Sum(o => o.Price_Modifier);
            var unitPrice   = product.Thumbnail_Price + optionTotal;
            var totalPrice  = unitPrice * dto.Quantity;

            return new PricePreviewResponseDto
            {
                BasePrice            = product.Thumbnail_Price,
                OptionModifiersTotal = optionTotal,
                TotalPrice           = totalPrice,
                SelectedOptions      = _mapper.Map<List<ProductOptionDto>>(selectedOptions),
            };
        }

        public async Task SetMaterialRequirementsAsync(int productId, List<ProductMaterialDto> materials)
        {
            var product = await _productRepo.GetByIdAsync(productId)
                ?? throw new KeyNotFoundException($"Product #{productId} not found.");

            var existing = _context.ProductMaterialRequirements
                .Where(pmr => pmr.Product_Id == productId);
            _context.ProductMaterialRequirements.RemoveRange(existing);

            foreach (var m in materials)
            {
                var item = await _inventoryRepo.GetByIdAsync(m.InventoryItemId)
                    ?? throw new KeyNotFoundException($"Inventory item #{m.InventoryItemId} not found.");

                _context.ProductMaterialRequirements.Add(new ProductMaterialRequirement
                {
                    Product_Id        = productId,
                    Inventory_Item_Id = m.InventoryItemId,
                    Quantity_Per_Unit = m.QuantityPerUnit,
                });
            }

            await _context.SaveChangesAsync();
        }
    }

    
}