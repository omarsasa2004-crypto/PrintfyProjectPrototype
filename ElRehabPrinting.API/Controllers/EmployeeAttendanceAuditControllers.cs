using ElRehabPrinting.API.DTOs.Attendance;
using ElRehabPrinting.API.DTOs.AuditLogs;
using ElRehabPrinting.API.DTOs.Common;
using ElRehabPrinting.API.DTOs.Employees;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElRehabPrinting.API.Controllers
{
    [ApiController]
    [Route("api/v1/employees")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeesController(IEmployeeService service) => _service = service;

        [HttpGet]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<EmployeeResponseDto>>.Success(result));
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(ApiResponse<EmployeeResponseDto>.Success(result));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return StatusCode(201, ApiResponse<EmployeeResponseDto>.Success(result));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return Ok(ApiResponse<EmployeeResponseDto>.Success(result));
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Deactivate(int id)
        {
            await _service.DeactivateAsync(id);
            return NoContent();
        }
    }

    [ApiController]
    [Route("api/v1/attendance")]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _service;
        public AttendanceController(IAttendanceService service) => _service = service;

        [HttpPost("check-in")]
        [Authorize(Roles = "Worker,Supervisor,Admin")]
        public async Task<IActionResult> CheckIn([FromBody] CheckInDto dto)
        {
            var result = await _service.CheckInAsync(dto);
            return StatusCode(201, ApiResponse<AttendanceResponseDto>.Success(result));
        }

        [HttpPost("check-out")]
        [Authorize(Roles = "Worker,Supervisor,Admin")]
        public async Task<IActionResult> CheckOut([FromBody] CheckOutDto dto)
        {
            var result = await _service.CheckOutAsync(dto);
            return Ok(ApiResponse<AttendanceResponseDto>.Success(result));
        }

        [HttpGet("employee/{employeeId:int}")]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            var result = await _service.GetByEmployeeAsync(employeeId);
            return Ok(ApiResponse<IEnumerable<AttendanceResponseDto>>.Success(result));
        }

        [HttpGet("today/{employeeId:int}")]
        public async Task<IActionResult> GetToday(int employeeId)
        {
            var result = await _service.GetTodayAsync(employeeId);
            return Ok(ApiResponse<AttendanceResponseDto?>.Success(result));
        }

        [HttpGet("date/{date}")]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> GetByDate(DateOnly date)
        {
            var result = await _service.GetByDateAsync(date);
            return Ok(ApiResponse<IEnumerable<AttendanceResponseDto>>.Success(result));
        }
    }

    [ApiController]
    [Route("api/v1/audit-logs")]
    [Authorize(Roles = "Admin")]
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogService _service;
        public AuditLogsController(IAuditLogService service) => _service = service;

        [HttpGet("actor/{actorId:int}")]
        public async Task<IActionResult> GetByActor(int actorId)
        {
            var result = await _service.GetByActorAsync(actorId);
            return Ok(ApiResponse<IEnumerable<AuditLogResponseDto>>.Success(result));
        }

        [HttpGet("entity/{entityType}/{entityId:int}")]
        public async Task<IActionResult> GetByEntity(string entityType, int entityId)
        {
            var result = await _service.GetByEntityAsync(entityType, entityId);
            return Ok(ApiResponse<IEnumerable<AuditLogResponseDto>>.Success(result));
        }

        [HttpGet("recent")]
        public async Task<IActionResult> GetRecent([FromQuery] int count = 50)
        {
            var result = await _service.GetRecentAsync(count);
            return Ok(ApiResponse<IEnumerable<AuditLogResponseDto>>.Success(result));
        }
    }
}
