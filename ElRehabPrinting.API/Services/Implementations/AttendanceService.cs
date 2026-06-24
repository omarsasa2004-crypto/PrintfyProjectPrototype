using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.Attendance;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _repo;
        private readonly IEmployeeRepository _employeeRepo;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public AttendanceService(IAttendanceRepository repo, IEmployeeRepository employeeRepo,
            IMapper mapper, AppDbContext context)
        {
            _repo = repo;
            _employeeRepo = employeeRepo;
            _mapper = mapper;
            _context = context;
        }

        public async Task<AttendanceResponseDto> CheckInAsync(CheckInDto dto)
        {
            var employee = await _employeeRepo.GetByIdAsync(dto.EmployeeId)
                ?? throw new KeyNotFoundException($"Employee #{dto.EmployeeId} not found.");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var existing = await _repo.GetByEmployeeAndDateAsync(dto.EmployeeId, today);

            if (existing is not null)
                throw new InvalidOperationException(
                    $"Employee #{dto.EmployeeId} has already checked in today.");

            var record = new Attendance
            {
                Employee_Id = dto.EmployeeId,
                Attendance_Date = today,
                Check_In_Time = DateTime.UtcNow,
                Notes = dto.Notes,
            };

            await _repo.AddAsync(record);
            await _context.SaveChangesAsync();

            var loaded = await _context.Attendances
                .Include(a => a.Employee)
                .FirstAsync(a => a.Id == record.Id);

            return _mapper.Map<AttendanceResponseDto>(loaded);
        }

        public async Task<AttendanceResponseDto> CheckOutAsync(CheckOutDto dto)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var record = await _repo.GetByEmployeeAndDateAsync(dto.EmployeeId, today)
                ?? throw new KeyNotFoundException(
                    $"No check-in found for employee #{dto.EmployeeId} today.");

            // Relies on the Phase 1e fix — Check_Out_Time must be nullable
            if (record.Check_Out_Time.HasValue)
                throw new InvalidOperationException(
                    $"Employee #{dto.EmployeeId} has already checked out today.");

            record.Check_Out_Time = DateTime.UtcNow;

            _repo.Update(record);
            await _context.SaveChangesAsync();

            var loaded = await _context.Attendances
                .Include(a => a.Employee)
                .FirstAsync(a => a.Id == record.Id);

            return _mapper.Map<AttendanceResponseDto>(loaded);
        }

        public async Task<IEnumerable<AttendanceResponseDto>> GetByEmployeeAsync(int employeeId)
        {
            var records = await _repo.GetByEmployeeAsync(employeeId);
            return _mapper.Map<IEnumerable<AttendanceResponseDto>>(records);
        }

        public async Task<AttendanceResponseDto?> GetTodayAsync(int employeeId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var record = await _repo.GetByEmployeeAndDateAsync(employeeId, today);
            return record is null ? null : _mapper.Map<AttendanceResponseDto>(record);
        }

        public async Task<IEnumerable<AttendanceResponseDto>> GetByDateAsync(DateOnly date)
        {
            var records = await _repo.GetByDateAsync(date);
            return _mapper.Map<IEnumerable<AttendanceResponseDto>>(records);
        }
    }
}
