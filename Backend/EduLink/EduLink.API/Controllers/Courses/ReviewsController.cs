using EduLink.Application.DTOs.Course;
using EduLink.Application.Interfaces.Services;
using EduLink.Application.Interfaces.Services.Course;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Courses
{
    [Route("api/reviews")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet("course/{courseId:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByCourse(
            Guid courseId,
            CancellationToken cancellationToken)
        {
            var reviews = await _reviewService.GetByCourseIdAsync(
                courseId,
                cancellationToken);

            return Ok(reviews);
        }

        [HttpPost("course/{courseId:guid}")]
        [Authorize]
        public async Task<IActionResult> Create(
            Guid courseId,
            [FromBody] CreateReviewDto dto,
            CancellationToken cancellationToken)
        {
            dto = dto with { CourseId = courseId };
            var review = await _reviewService.CreateAsync(
                dto,
                cancellationToken);

            return Ok(review);
        }

        [HttpDelete("{reviewId:guid}")]
        [Authorize]
        public async Task<IActionResult> Delete(
            Guid reviewId,
            CancellationToken cancellationToken)
        {
            await _reviewService.DeleteAsync(
                reviewId,
                cancellationToken);

            return NoContent();
        }
    }
}