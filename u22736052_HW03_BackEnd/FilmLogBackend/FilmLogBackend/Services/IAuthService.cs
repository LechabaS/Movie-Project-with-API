using System.Security.Claims;

namespace FilmLogBackend.Services
{
    public interface IAuthService
    {
        string GenerateJwtToken(int userId, string email);
        int? GetUserIdFromToken(string token);
        int? GetCurrentUserId(ClaimsPrincipal user);
    }
}