using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ElRehabPrinting.API.Helpers
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? user.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (value is null)
                throw new UnauthorizedAccessException("User ID claim not found in token.");

            return int.Parse(value);
        }

        public static string GetRole(this ClaimsPrincipal user)
            => user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        public static string GetEmail(this ClaimsPrincipal user)
            => user.FindFirstValue(JwtRegisteredClaimNames.Email)
            ?? user.FindFirstValue(ClaimTypes.Email)
            ?? string.Empty;
    }
}