using EduLink.Application.DTOs.Auth;

namespace EduLink.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(
            RegisterDto request,
            CancellationToken cancellationToken = default);

        Task<AuthResponseDto> LoginAsync(
            LoginDto request,
            CancellationToken cancellationToken = default);

        Task<AuthResponseDto> RefreshTokenAsync(
            TokenResponseDto request,
            CancellationToken cancellationToken = default);

        Task ForgotPasswordAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task ResetPasswordAsync(
            ResetPasswordDto request,
            CancellationToken cancellationToken = default);

        Task LogoutAsync(
            Guid userId,
            CancellationToken cancellationToken = default);
    }
}