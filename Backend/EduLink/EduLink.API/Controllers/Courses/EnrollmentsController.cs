using EduLink.Application.Interfaces.Services.Course;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Courses
{
    [Route("api/enrollments")]
    [ApiController]
    [Authorize]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly ILogger<EnrollmentsController> _logger;

        public EnrollmentsController(
            IEnrollmentService enrollmentService,
            ILogger<EnrollmentsController> logger)
        {
            _enrollmentService = enrollmentService;
            _logger = logger;
        }

        [HttpPut("{enrollmentId:guid}/progress")]
        public async Task<IActionResult> UpdateProgress(
            Guid enrollmentId,
            [FromBody] UpdateProgressRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                await _enrollmentService.UpdateProgressAsync(
                    enrollmentId,
                    request.ProgressPercentage,
                    cancellationToken);
                return Ok(new { message = "Progress updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update progress for enrollment {EnrollmentId}", enrollmentId);
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class UpdateProgressRequest
    {
        public decimal ProgressPercentage { get; set; }
    }
}
