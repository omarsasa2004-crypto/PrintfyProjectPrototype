using AutoMapper;
using ElRehabPrinting.API.DTOs.Auth;
using ElRehabPrinting.API.Models;
namespace ElRehabPrinting.API.Mappings
{
    public class AuthMappingProfile:Profile
    {
        public AuthMappingProfile() 
        {
            CreateMap<RegisterRequestDto, User>()
                    .ForMember(dest => dest.Id, opt => opt.Ignore())
                    .ForMember(dest => dest.Password_Hash, opt => opt.Ignore())
                    .ForMember(dest => dest.Role, opt => opt.Ignore())
                    .ForMember(dest => dest.Status, opt => opt.Ignore())
                    .ForMember(dest => dest.Refresh_Token, opt => opt.Ignore())
                    .ForMember(dest => dest.Created_At, opt => opt.Ignore())
                    .ForMember(dest => dest.Updated_At, opt => opt.Ignore())
                    .ForMember(dest => dest.Is_Deleted, opt => opt.Ignore());

        }
    }
}
