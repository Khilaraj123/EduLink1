using EduLink.Application.DTOs.Certificate;
using EduLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Certificates
{
    [Route("api/[controller]")]
    [ApiController]
    public class VerificationController : ControllerBase
    {
        private readonly ICertificateService _certificateService;
        private readonly ILogger<VerificationController> _logger;

        public VerificationController(ICertificateService certificateService, ILogger<VerificationController> logger)
        {
            _certificateService = certificateService;
            _logger = logger;
        }

        [HttpGet("verify/{verificationCode}")]
        [AllowAnonymous]
        public async Task<ActionResult<CertificateVerificationDto>> VerifyAsync(string verificationCode, CancellationToken cancellationToken = default)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(verificationCode))
                    return BadRequest(new { message = "Verification code is required." });

                var certificate = await _certificateService.GetByVerificationCodeAsync(
                    verificationCode,
                    cancellationToken);

                _logger.LogInformation("Certificate verified with code {Code}", verificationCode);

                return Ok(new CertificateVerificationDto
                {
                    IsValid = true,
                    CertificateId = certificate.Id,
                    UserName = certificate.UserName,
                    CourseName = certificate.CourseName,
                    IssuedDate = certificate.IssuedAt,
                    VerificationCode = verificationCode
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Certificate verification failed for code {Code}", verificationCode);

                return NotFound(new
                {
                    isValid = false,
                    message = "Invalid or expired verification code"
                });
            }
        }

        [HttpGet("validate/{verificationCode}")]
        [AllowAnonymous]
        public async Task<ActionResult<object>> ValidateAsync(string verificationCode, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(verificationCode))
                    return Ok(new { isValid = false });

                var certificate = await _certificateService.GetByVerificationCodeAsync(
                    verificationCode,
                    cancellationToken);

                return Ok(new { isValid = true });
            }
            catch
            {
                return Ok(new { isValid = false });
            }
        }
    }
}
