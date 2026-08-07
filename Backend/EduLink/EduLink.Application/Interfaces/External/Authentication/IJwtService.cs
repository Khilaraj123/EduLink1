using System.Security.Claims;

namespace EduLink.Application.Interfaces.External.Authentication
{
    public interface IJwtService
    {
        string GenerateAccessToken(
            Guid userId,
            string email,
            IReadOnlyCollection<string> roles,
            IReadOnlyCollection<Claim>? additionalClaims = null);

        string GenerateRefreshToken();

        DateTime GetAccessTokenExpiryUtc();

        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
