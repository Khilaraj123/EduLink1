using EduLink.Application.DTOs.Certificate;
using EduLink.Application.Interfaces.Services;
using EduLink.Application.Interfaces.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Certificates
{
    [Route("api/[controller]")]
    [ApiController]
    public class CertificatesController : ControllerBase
    {
        private readonly ICertificateService _certificateService;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<CertificatesController> _logger;

        public CertificatesController(ICertificateService certificateService, ICurrentUserService currentUserService, ILogger<CertificatesController> logger)
        {
            _certificateService = certificateService;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        [HttpGet("{certificateId:guid}", Name = "GetCertificateById")]
        [AllowAnonymous]
        public async Task<ActionResult<CertificateDto>> GetByIdAsync(Guid certificateId, CancellationToken cancellationToken = default)
        {
            try
            {
                var certificate = await _certificateService.GetByIdAsync(certificateId, cancellationToken);
                return Ok(certificate);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to get certificate {CertificateId}", certificateId);
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("user/my-certificates")]
        [Authorize]
        public async Task<ActionResult<IReadOnlyCollection<CertificateDto>>> GetMyAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUserService.GetUserId();
                var certificates = await _certificateService.GetByUserIdAsync(userId, cancellationToken);
                return Ok(certificates);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access attempt to my certificates");
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get your certificate");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("user/{userId:guid}")]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<ActionResult<IReadOnlyCollection<CertificateDto>>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var certificates = await _certificateService.GetByUserIdAsync(userId, cancellationToken);
                return Ok(certificates);
            }
            catch(Exception ex)
            {
                _logger.LogWarning(ex, "Failed to get certificates for user {userId}", userId);
                return NotFound(new {message = ex.Message});
            }
        }

        [HttpPost("issue")]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<ActionResult<CertificateDto>> IssueAsync(IssueCertificateDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var certificate = await _certificateService.IssueAsync(
                    dto.UserId,
                    dto.CourseId,
                    cancellationToken);

                _logger.LogInformation(
                    "Certificate issued to user {UserId} for course {CourseId}",
                    dto.UserId,
                    dto.CourseId);

                return CreatedAtRoute("GetCertificateById", new { certificateId = certificate.Id }, certificate);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to issue certificate");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{certificateId:guid}/download")]
        [Authorize]
        public async Task<IActionResult> DownloadAsync(Guid certificateId, CancellationToken cancellationToken = default)
        {
            try
            {
                var certificate = await _certificateService.GetByIdAsync(certificateId, cancellationToken);
                var currentUserId = _currentUserService.GetUserId();

                if (certificate.UserId != currentUserId && !User.IsInRole("Admin") && !User.IsInRole("Instructor"))
                    return Forbid();

                if (string.IsNullOrEmpty(certificate.PdfUrl))
                    return BadRequest(new { message = "Certificate PDF not available" });

                var wwwrootPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"));
                var relativePath = certificate.PdfUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                var physicalPath = Path.GetFullPath(Path.Combine(wwwrootPath, relativePath));

                if (!physicalPath.StartsWith(wwwrootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("Blocked path traversal attempt for certificate {CertificateId}: {PdfUrl}", certificateId, certificate.PdfUrl);
                    return BadRequest(new { message = "Invalid certificate file path" });
                }

                if (!System.IO.File.Exists(physicalPath))
                    return NotFound(new { message = "Certificate PDF file not found on disk" });

                var stream = new FileStream(physicalPath, FileMode.Open, FileAccess.Read);
                return File(stream, "application/pdf", $"certificate-{certificate.VerificationCode}.pdf");
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to download certificate {CertificateId}", certificateId);
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
