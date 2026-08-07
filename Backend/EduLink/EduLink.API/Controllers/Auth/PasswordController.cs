using EduLink.Application.DTOs.Auth;
using EduLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<PasswordController> _logger;

        public PasswordController(IAuthService authService, ILogger<PasswordController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("forgot")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPasswordAsync(
        ForgotPasswordDto request,
        CancellationToken cancellationToken = default)
        {
            try
            {
                await _authService.ForgotPasswordAsync(request.Email, cancellationToken);

                _logger.LogInformation("Password reset requested for email {Email}", request.Email);

                // Always return success to prevent email enumeration
                return Ok(new
                {
                    message = "If the email exists, a password reset link has been sent."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Forgot password failed for email {Email}", request.Email);

                // Still return success to prevent email enumeration
                return Ok(new
                {
                    message = "If the email exists, a password reset link has been sent."
                });
            }
        }

        [HttpPost("reset")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Token))
                    return BadRequest(new { message = "Reset Token is required" });

                await _authService.ResetPasswordAsync(dto, cancellationToken);

                _logger.LogInformation("Password reset successfully for email {Email}", dto.Email);

                return Ok(new { message = "Password has been reset successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Password reset failed for email {Email}", dto.Email);
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
