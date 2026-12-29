using System.Net;
using EduLink.Application.DTOs.Auth;
using EduLink.Application.Interfaces.External;
using EduLink.Application.Interfaces.External.Authentication;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services;
using EduLink.Domain.Common;
using Microsoft.Extensions.Logging;
using EduLink.Domain.Identity.Aggregates;
using Microsoft.AspNetCore.Identity;

namespace EduLink.Infrastructure.Services.Authentication;

public sealed class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly SignInManager<User> _signInManager;
    private readonly IJwtService _jwtService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailQueue _emailQueue;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<User> userManager,
        IUserRepository userRepository,
        ITokenService tokenService,
        SignInManager<User> signInManager,
        IJwtService jwtService,
        IUnitOfWork unitOfWork,
        IEmailQueue emailQueue,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _userRepository = userRepository;
        _tokenService = tokenService;
        _signInManager = signInManager;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
        _emailQueue = emailQueue;
        _logger = logger;
    }

    public async Task<AuthResponseDto> RegisterAsync(
        RegisterDto request,
        CancellationToken cancellationToken = default)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (existingUser is not null)
            throw new DomainException("A user with this email already exists.");

        var allowedRoles = new[] { "Student", "Instructor" };
        if (!allowedRoles.Contains(request.Role, StringComparer.OrdinalIgnoreCase))
            throw new DomainException("Invalid role specified. Allowed roles are Student or Instructor.");

        var normalizedRole = allowedRoles.First(r => string.Equals(r, request.Role, StringComparison.OrdinalIgnoreCase));

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var user = new User(request.FullName, request.Email)
            {
                UserName = request.Email
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new DomainException($"User registration failed: {errors}");
            }

            // Assign selected role
            var roleResult = await _userManager.AddToRoleAsync(user, normalizedRole);
            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                throw new DomainException($"Failed to assign role: {errors}");
            }

            var tokenResponse = await _tokenService.GenerateTokensAsync(user, cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return new AuthResponseDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                IsVerified = user.IsVerified,
                Role = normalizedRole,
                AccessToken = tokenResponse.AccessToken,
                RefreshToken = tokenResponse.RefreshToken,
                ExpiresAt = tokenResponse.ExpiresAt
            };
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<AuthResponseDto> LoginAsync(
        LoginDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken)
            ?? throw new DomainException("Invalid email or password.");

        if (!user.IsActive)
            throw new DomainException("Your account is inactive.");

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
            throw new DomainException("Invalid email or password.");

        user.RecordLogin();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var roles = await _userManager.GetRolesAsync(user);
        var tokenResponse = await _tokenService.GenerateTokensAsync(user, cancellationToken);

        return new AuthResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email!,
            IsVerified = user.IsVerified,
            Role = roles.FirstOrDefault() ?? "Student",
            AccessToken = tokenResponse.AccessToken,
            RefreshToken = tokenResponse.RefreshToken,
            ExpiresAt = tokenResponse.ExpiresAt
        };
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(
        TokenResponseDto request,
        CancellationToken cancellationToken = default)
    {
        var tokenResponse = await _tokenService.RefreshTokenAsync(
            request.AccessToken,
            request.RefreshToken,
            cancellationToken);

        var user = await ExtractUserFromTokenAsync(tokenResponse.AccessToken, cancellationToken);

        var roles = await _userManager.GetRolesAsync(user);

        return new AuthResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email!,
            IsVerified = user.IsVerified,
            Role = roles.FirstOrDefault() ?? "Student",
            AccessToken = tokenResponse.AccessToken,
            RefreshToken = tokenResponse.RefreshToken,
            ExpiresAt = tokenResponse.ExpiresAt
        };
    }

    public async Task ForgotPasswordAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null)
            return; // Don't leak that the email doesn't exist

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var encodedEmail = WebUtility.HtmlEncode(email);
        var encodedToken = WebUtility.UrlEncode(resetToken);

        _emailQueue.QueueEmail(
            email,
            "EduLink Password Reset Request",
            $"<p>Hello {encodedEmail},</p><p>Use the following token to reset your password:</p><p><code>{WebUtility.HtmlEncode(resetToken)}</code></p><p>Query token: <code>{encodedToken}</code></p>",
            isHtml: true);

        _logger.LogInformation("Password reset email queued for {Email}", email);
    }

    public async Task ResetPasswordAsync(
        ResetPasswordDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken)
            ?? throw new DomainException("User not found.");

        var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new DomainException($"Password reset failed: {errors}");
        }

        user.OnPasswordChanged();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task LogoutAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await _tokenService.RevokeRefreshTokenAsync(userId, cancellationToken);
    }

    // ----------------------
    // Private Helpers
    // ----------------------

    private async Task<User> ExtractUserFromTokenAsync(
        string accessToken,
        CancellationToken cancellationToken)
    {
        var principal = _jwtService.GetPrincipalFromExpiredToken(accessToken);

        if (principal is null)
            throw new DomainException("Invalid token.");

        var userIdClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            throw new DomainException("Invalid token claims.");

        return await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new DomainException("User not found.");
    }
}