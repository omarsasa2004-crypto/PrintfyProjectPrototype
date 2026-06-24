using ElRehabPrinting.API.DTOs.Auth;

namespace ElRehabPrinting.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
        Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto);
        Task LogoutAsync(int userId);
        Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
    }
}