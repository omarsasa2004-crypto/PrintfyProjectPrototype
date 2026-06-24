using AutoMapper;
using ElRehabPrinting.API.DTOs.Products;
using ElRehabPrinting.API.Models;
namespace ElRehabPrinting.API.Mappings
{
    public class ProductMappingProfile:Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<CreateProductDto, Product>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Is_Active, o => o.Ignore())
                .ForMember(d => d.Created_At, o => o.Ignore())
                .ForMember(d => d.Updated_At, o => o.Ignore());


            CreateMap<Product, ProductResponseDto>();
                //.ForMember(d=>d.Options,o=>o.MapFrom(s=>s.MaterialRequirements));
                

            CreateMap<ProductOption, ProductOptionDto>()
                .ForMember(d => d.OptionName, o => o.MapFrom(s => s.Option_Name))
                .ForMember(d => d.GroupName, o => o.MapFrom(s => s.Group_Name))
                .ForMember(d => d.Price_Modifier, o => o.MapFrom(s => s.Price_Modifier));


        }
    }
}
