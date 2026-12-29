using EduLink.Application.DTOs.Auth;
using EduLink.Application.Interfaces.External.Authentication;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Domain.Common;
using EduLink.Domain.Identity.Aggregates;
using EduLink.Infrastructure.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Infrastructure.Services.Authentication;

public sealed class RefreshTokenService : ITokenService
{
    private readonly IJwtService _jwtService;
    private readonly IOptions<JwtSettings> _settings;
    private readonly UserManager<User> _userManager;
    private readonly IApplicationDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RefreshTokenService> _logger;

    public RefreshTokenService(
        IJwtService jwtService,
        IOptions<JwtSettings> settings,
        UserManager<User> userManager,
        IApplicationDbContext dbContext,
        IUnitOfWork unitOfWork,
        ILogger<RefreshTokenService> logger)
    {
        _jwtService = jwtService;
        _settings = settings;
        _userManager = userManager;
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<TokenResponseDto> GenerateTokensAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var accessToken = _jwtService.GenerateAccessToken(
            user.Id,
            user.Email!,
            roles.ToList());

        var refreshTokenStr = _jwtService.GenerateRefreshToken();
        var refreshTokenExpiryUtc = DateTime.UtcNow.AddDays(_settings.Value.RefreshTokenExpiryDays);

        var refreshToken = user.AddRefreshToken(refreshTokenStr, refreshTokenExpiryUtc);
        _dbContext.RefreshTokens.Add(refreshToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Access and refresh tokens generated for user {UserId}", user.Id);

        return new TokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenStr,
            ExpiresAt = _jwtService.GetAccessTokenExpiryUtc()
        };
    }

    public async Task<TokenResponseDto> RefreshTokenAsync(
     string accessToken,
     string refreshToken,
     CancellationToken cancellationToken = default)
    {
        var principal = _jwtService.GetPrincipalFromExpiredToken(accessToken);

        if (principal is null)
        {
            _logger.LogWarning("Token refresh rejected: invalid access token");
            throw new DomainException("Invalid access token.");
        }

        var userIdClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            _logger.LogWarning("Token refresh rejected: invalid NameIdentifier claim");
            throw new DomainException("Invalid token claims.");
        }

        var isValid = await ValidateRefreshTokenAsync(userId, refreshToken, cancellationToken);

        if (!isValid)
        {
            _logger.LogWarning("Token refresh rejected for user {UserId}: refresh token is invalid or expired", userId);
            throw new DomainException("Refresh token is invalid or expired.");
        }

        var user = await _dbContext.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new DomainException("User not found.");

        // Revoke old token
        user.RevokeToken(refreshToken, revokeDescendants: false);

        var roles = await _userManager.GetRolesAsync(user);

        var newAccessToken = _jwtService.GenerateAccessToken(
            user.Id,
            user.Email!,
            roles.ToList());

        var newRefreshTokenStr = _jwtService.GenerateRefreshToken();
        var newRefreshTokenExpiryUtc = DateTime.UtcNow.AddDays(_settings.Value.RefreshTokenExpiryDays);

        var rt = user.AddRefreshToken(newRefreshTokenStr, newRefreshTokenExpiryUtc);
        _dbContext.RefreshTokens.Add(rt);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Tokens refreshed and previous refresh token revoked for user {UserId}", user.Id);

        // Return the NEW tokens, not the old ones
        return new TokenResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshTokenStr,
            ExpiresAt = _jwtService.GetAccessTokenExpiryUtc()
        };
    }

    public async Task<bool> ValidateRefreshTokenAsync(
        Guid userId,
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null)
            return false;

        var token = user.RefreshTokens.FirstOrDefault(t => t.Token == refreshToken);

        return token?.IsActive ?? false;
    }

    public async Task RevokeRefreshTokenAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new DomainException("User not found.");

        user.RevokeAllTokens();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("All refresh tokens revoked for user {UserId}", userId);
    }
}
