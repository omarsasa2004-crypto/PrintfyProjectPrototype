using AutoMapper;
using ElRehabPrinting.API.DTOs.Users;
using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Mappings
{
    public class UserMappingProfile:Profile
    {
        public UserMappingProfile() 
        {
            CreateMap<CreateUserDto, User>()
               .ForMember(dest => dest.Id, opt => opt.Ignore())
               .ForMember(dest => dest.Password_Hash, opt => opt.Ignore())
               .ForMember(dest => dest.Refresh_Token, opt => opt.Ignore())
               .ForMember(dest => dest.Created_At, opt => opt.Ignore())
               .ForMember(dest => dest.Updated_At, opt => opt.Ignore())
               .ForMember(dest => dest.Is_Deleted, opt => opt.Ignore());

            CreateMap<User, UserResponseDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(s => s.Employee != null ? s.Employee.Name : null))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(s => s.Created_At));


        }
    }
}
