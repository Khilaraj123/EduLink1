using EduLink.Application.DTOs.Auth;
using EduLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Auth
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _authService.RegisterAsync(dto, cancellationToken);

                _logger.LogInformation("User {Email} registered successfully.", dto.Email);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration failed for email {Email}", dto.Email);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _authService.LoginAsync(dto, cancellationToken);
                _logger.LogInformation("User {Email} loggedin successfully", dto.Email);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Login failed for {Email}", dto.Email);
                return Unauthorized(new {message = ex.Message });
            }
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> RefreshTokenAsync(TokenResponseDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _authService.RefreshTokenAsync(dto, cancellationToken);
                return Ok(response);
            }
            catch(Exception ex)
            {
                _logger.LogWarning(ex, "Token refresh failed");
                return Unauthorized(new {message = "Invalid or expired refresh token" });
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> LogoutAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (!Guid.TryParse(userId, out var userIdGuid))
                    return BadRequest(new { message = "Invalid user ID" });

                await _authService.LogoutAsync(userIdGuid, cancellationToken);

                _logger.LogInformation("User {UserId} logged out successfully", userIdGuid);

                return Ok(new { message = "Logged out successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logout failed");
                return BadRequest(new { message = ex.Message });
            }
        }
    }

}
