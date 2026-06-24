using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.Users;
using ElRehabPrinting.API.Helpers;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;
        private readonly IAuditLogService _auditLog;

        private static readonly HashSet<string> AllowedRoles =
            new() { "User", "Admin", "Supervisor", "Accountant", "Worker" };

        public UserService(IUserRepository userRepo, IMapper mapper,
            IAuditLogService auditLog)
        {
            _userRepo = userRepo;
            _mapper = mapper;
            _auditLog = auditLog;
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
        {
            var users = await _userRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<UserResponseDto>>(users);
        }

        public async Task<UserResponseDto> GetByIdAsync(int id)
        {
            var user = await _userRepo.GetWithEmployeeAsync(id)
                ?? throw new KeyNotFoundException($"User #{id} not found.");
            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
        {
            if (await _userRepo.ExistsByEmailAsync(dto.Email))
                throw new ArgumentException("Email is already registered.");

            if (!AllowedRoles.Contains(dto.Role))
                throw new ArgumentException($"Invalid role '{dto.Role}'.");

            var user = _mapper.Map<User>(dto);
            user.Password_Hash = PasswordHelper.Hash(dto.Password);
            user.Status = "ACTIVE";
            user.Created_At = DateTime.UtcNow;
            user.Updated_At = DateTime.UtcNow;

            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto> UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _userRepo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"User #{id} not found.");

            user.Name = dto.Name;
            user.Phone = dto.Phone;
            user.Updated_At = DateTime.UtcNow;

            _userRepo.Update(user);
            await _userRepo.SaveChangesAsync();

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task ChangeRoleAsync(int id, ChangeRoleDto dto)
        {
            if (!AllowedRoles.Contains(dto.NewRole))
                throw new ArgumentException($"Invalid role '{dto.NewRole}'.");

            var user = await _userRepo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"User #{id} not found.");

            var oldRole = user.Role;
            user.Role = dto.NewRole;
            user.Updated_At = DateTime.UtcNow;

            _userRepo.Update(user);
            await _userRepo.SaveChangesAsync();

            await _auditLog.LogAsync(null, "Admin", "CHANGE_ROLE", "User", id, oldRole, dto.NewRole);
        }

        public async Task DeactivateAsync(int id, int requesterId)
        {
            if (id == requesterId)
                throw new InvalidOperationException("You cannot deactivate your own account.");

            var user = await _userRepo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"User #{id} not found.");

            user.Is_Deleted = true;
            user.Updated_At = DateTime.UtcNow;

            _userRepo.Update(user);
            await _userRepo.SaveChangesAsync();
        }
    }
}