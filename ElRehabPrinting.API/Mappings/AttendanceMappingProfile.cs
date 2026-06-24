using AutoMapper;
using ElRehabPrinting.API.DTOs.Attendance;
using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Mappings
{
    public class AttendanceMappingProfile : Profile
    {
        public AttendanceMappingProfile()
        {
            // No inbound mapping — service creates Attendance entity directly
            // ── Attendance → AttendanceResponseDto ───────────────────────
            CreateMap<Attendance, AttendanceResponseDto>()
                .ForMember(d => d.EmployeeName,    o => o.MapFrom(s =>
                    s.Employee != null ? s.Employee.Name : string.Empty))
                .ForMember(d => d.AttendanceDate,  o => o.MapFrom(s => s.Attendance_Date))
                .ForMember(d => d.CheckInTime,     o => o.MapFrom(s => s.Check_In_Time))
                .ForMember(d => d.CheckOutTime,    o => o.MapFrom(s => s.Check_Out_Time));
        }
    }
}
