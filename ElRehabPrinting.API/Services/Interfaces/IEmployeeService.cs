using ElRehabPrinting.API.DTOs.Attendance;
using ElRehabPrinting.API.DTOs.Employees;

namespace ElRehabPrinting.API.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeResponseDto>> GetAllAsync();
        Task<EmployeeResponseDto> GetByIdAsync(int id);
        Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto);
        Task<EmployeeResponseDto> UpdateAsync(int id, UpdateEmployeeDto dto);
        Task DeactivateAsync(int id);
    }

    public interface IAttendanceService
    {
        Task<AttendanceResponseDto> CheckInAsync(CheckInDto dto);
        Task<AttendanceResponseDto> CheckOutAsync(CheckOutDto dto);
        Task<IEnumerable<AttendanceResponseDto>> GetByEmployeeAsync(int employeeId);
        Task<AttendanceResponseDto?> GetTodayAsync(int employeeId);
        Task<IEnumerable<AttendanceResponseDto>> GetByDateAsync(DateOnly date);
    }
}
