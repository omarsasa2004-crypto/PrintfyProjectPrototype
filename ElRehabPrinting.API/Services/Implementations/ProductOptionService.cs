using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.Products;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class ProductOptionService : IProductOptionService
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public ProductOptionService(IMapper mapper, AppDbContext context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<IEnumerable<ProductOptionDto>> GetByProductAsync(int productId)
        {
            var options = await _context.ProductOptions
                .Where(po => po.Product_Id == productId && po.Is_Active)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ProductOptionDto>>(options);
        }

        public async Task<ProductOptionDto> CreateAsync(int productId, CreateProductOptionDto dto)
        {
            var exists = await _context.Products.AnyAsync(p => p.Id == productId && p.Is_Active);
            if (!exists) throw new KeyNotFoundException($"Product #{productId} not found.");

            var option = _mapper.Map<ProductOption>(dto);
            option.Product_Id = productId;
            option.Is_Active = true;
            option.Created_At = DateTime.UtcNow;

            _context.ProductOptions.Add(option);
            await _context.SaveChangesAsync();

            return _mapper.Map<ProductOptionDto>(option);
        }

        public async Task<ProductOptionDto> UpdateAsync(int optionId, UpdateProductOptionDto dto)
        {
            var option = await _context.ProductOptions.FindAsync(optionId)
                ?? throw new KeyNotFoundException($"Option #{optionId} not found.");

            option.Group_Name = dto.GroupName;
            option.Option_Name = dto.OptionName;
            option.Price_Modifier = dto.Price_Modifier;
            option.Sort_Order = dto.SortOrder;

            await _context.SaveChangesAsync();
            return _mapper.Map<ProductOptionDto>(option);
        }

        public async Task DeactivateAsync(int optionId)
        {
            var option = await _context.ProductOptions.FindAsync(optionId)
                ?? throw new KeyNotFoundException($"Option #{optionId} not found.");

            option.Is_Active = false;
            await _context.SaveChangesAsync();
        }
    }
}
