using ElRehabPrinting.API.DTOs.Users;

namespace ElRehabPrinting.API.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponseDto>> GetAllAsync();
        Task<UserResponseDto> GetByIdAsync(int id);
        Task<UserResponseDto> CreateAsync(CreateUserDto dto);
        Task<UserResponseDto> UpdateAsync(int id, UpdateUserDto dto);
        Task ChangeRoleAsync(int id, ChangeRoleDto dto);
        Task DeactivateAsync(int id, int requesterId);
    }
}