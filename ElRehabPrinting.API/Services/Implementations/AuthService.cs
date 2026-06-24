using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.Auth;
using ElRehabPrinting.API.Helpers;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly JwtHelper _jwt;
        private readonly IMapper _mapper;

        public AuthService(IUserRepository userRepo, JwtHelper jwt,
            IMapper mapper)
        {
            _userRepo = userRepo;
            _jwt = jwt;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
        {
            if (await _userRepo.ExistsByEmailAsync(dto.Email))
                throw new ArgumentException("Email is already registered.");

            var user = _mapper.Map<User>(dto);
            user.Password_Hash = PasswordHelper.Hash(dto.Password);
            user.Role = "User";
            user.Status = "ACTIVE";
            user.Refresh_Token = JwtHelper.GenerateRefreshToken();
            user.Created_At = DateTime.UtcNow;
            user.Updated_At = DateTime.UtcNow;

            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();

            return BuildAuthResponse(user);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email)
                ?? throw new KeyNotFoundException("Invalid email or password.");

            if (!PasswordHelper.Verify(dto.Password, user.Password_Hash))
                throw new UnauthorizedAccessException("Invalid email or password.");

            if (user.Status != "ACTIVE")
                throw new UnauthorizedAccessException("Account is deactivated.");

            user.Refresh_Token = JwtHelper.GenerateRefreshToken();
            user.Updated_At = DateTime.UtcNow;
            _userRepo.Update(user);
            await _userRepo.SaveChangesAsync();

            return BuildAuthResponse(user);
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
        {
            var user = await _userRepo.FirstOrDefaultAsync(
                u => u.Refresh_Token == dto.RefreshToken && !u.Is_Deleted)
                ?? throw new UnauthorizedAccessException("Invalid or expired refresh token.");

            user.Refresh_Token = JwtHelper.GenerateRefreshToken();
            user.Updated_At = DateTime.UtcNow;
            _userRepo.Update(user);
            await _userRepo.SaveChangesAsync();

            return BuildAuthResponse(user);
        }

        public async Task LogoutAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found.");

            user.Refresh_Token = null;
            user.Updated_At = DateTime.UtcNow;
            _userRepo.Update(user);
            await _userRepo.SaveChangesAsync();
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await _userRepo.GetByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found.");

            if (!PasswordHelper.Verify(dto.CurrentPassword, user.Password_Hash))
                throw new ArgumentException("Current password is incorrect.");

            user.Password_Hash = PasswordHelper.Hash(dto.NewPassword);
            user.Refresh_Token = null; // force re-login on all devices
            user.Updated_At = DateTime.UtcNow;
            _userRepo.Update(user);
            await _userRepo.SaveChangesAsync();
        }

        private AuthResponseDto BuildAuthResponse(User user) => new()
        {
            AccessToken = _jwt.GenerateAccessToken(user),
            RefreshToken = user.Refresh_Token!,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15),
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
        };
    }
}