using EduLink.Application.DTOs.Auth;
using EduLink.Domain.Identity.Aggregates;

namespace EduLink.Application.Interfaces.External.Authentication
{
    public interface ITokenService
    {
        Task<TokenResponseDto> GenerateTokensAsync(
            User user,
            CancellationToken cancellationToken = default);

        Task<TokenResponseDto> RefreshTokenAsync(
            string accessToken,
            string refreshToken,
            CancellationToken cancellationToken = default);

        Task RevokeRefreshTokenAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<bool> ValidateRefreshTokenAsync(
            Guid userId,
            string refreshToken,
            CancellationToken cancellationToken = default);
    }
}
