using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.Employees;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public EmployeeService(IEmployeeRepository repo, IUserRepository userRepo,
            IMapper mapper, AppDbContext context)
        {
            _repo = repo;
            _userRepo = userRepo;
            _mapper = mapper;
            _context = context;
        }

        public async Task<IEnumerable<EmployeeResponseDto>> GetAllAsync()
        {
            var employees = await _repo.GetActiveEmployeesAsync();
            return _mapper.Map<IEnumerable<EmployeeResponseDto>>(employees);
        }

        public async Task<EmployeeResponseDto> GetByIdAsync(int id)
        {
            var employee = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Employee #{id} not found.");
            return _mapper.Map<EmployeeResponseDto>(employee);
        }

        public async Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto)
        {
            var user = await _userRepo.GetByIdAsync(dto.UserId)
                ?? throw new KeyNotFoundException($"User #{dto.UserId} not found.");

            var alreadyLinked = await _repo.GetByUserIdAsync(dto.UserId);
            if (alreadyLinked is not null)
                throw new InvalidOperationException($"User #{dto.UserId} already has an employee record.");

            var employee = _mapper.Map<Employee>(dto);
            employee.Name = user.Name; // copy from linked User
            employee.Is_Active = true;
            employee.Created_At = DateTime.UtcNow;

            await _repo.AddAsync(employee);
            await _context.SaveChangesAsync();

            return _mapper.Map<EmployeeResponseDto>(employee);
        }

        public async Task<EmployeeResponseDto> UpdateAsync(int id, UpdateEmployeeDto dto)
        {
            var employee = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Employee #{id} not found.");

            employee.Phone = dto.Phone;
            employee.Address = dto.Address;
            employee.Salary = dto.Salary;

            _repo.Update(employee);
            await _context.SaveChangesAsync();

            return _mapper.Map<EmployeeResponseDto>(employee);
        }

        public async Task DeactivateAsync(int id)
        {
            var employee = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Employee #{id} not found.");

            employee.Is_Active = false;

            _repo.Update(employee);
            await _context.SaveChangesAsync();
        }
    }
}
