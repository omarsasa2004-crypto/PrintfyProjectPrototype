using AutoMapper;
using ElRehabPrinting.API.DTOs.Employees;
using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Mappings
{
    public class EmployeeMappingProfile : Profile
    {
        public EmployeeMappingProfile()
        {
            // ── CreateEmployeeDto → Employee ──────────────────────────────
            CreateMap<CreateEmployeeDto, Employee>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Name, o => o.Ignore())   // copied from User.Name by service
                .ForMember(d => d.Is_Active, o => o.Ignore())   // set to true by service
                .ForMember(d => d.Created_At, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.Attendances, o => o.Ignore())
                .ForMember(d => d.User_Id, o => o.MapFrom(s => s.UserId))
                .ForMember(d => d.National_Id, o => o.MapFrom(s => s.NationalId))
                .ForMember(d => d.Hire_Date, o => o.MapFrom(s => s.HireDate));

            // ── Employee → EmployeeResponseDto ────────────────────────────
            CreateMap<Employee, EmployeeResponseDto>()
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.User_Id))
                .ForMember(d => d.UserEmail, o => o.MapFrom(s =>
                    s.User != null ? s.User.Email : string.Empty))
                .ForMember(d => d.National_Id, o => o.MapFrom(s => s.National_Id))
                .ForMember(d => d.HireDate, o => o.MapFrom(s => s.Hire_Date))
                .ForMember(d => d.IsActive, o => o.MapFrom(s => s.Is_Active))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.Created_At));
        }
    }
}