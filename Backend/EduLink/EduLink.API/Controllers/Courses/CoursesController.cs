using EduLink.Application.DTOs.Course;
using EduLink.Application.Interfaces.Services;
using EduLink.Application.Interfaces.Services.Course;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.SharedKernel.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Courses
{
    [Route("api/courses")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICurrentUserService _currentUserService;

        public CoursesController(
            ICourseService courseService,
            IEnrollmentService enrollmentService,
            ICurrentUserService currentUserService)
        {
            _courseService = courseService;
            _enrollmentService = enrollmentService;
            _currentUserService = currentUserService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Admin"))
            {
                var allCourses = await _courseService.GetAllAsync(cancellationToken);
                return Ok(allCourses);
            }

            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Instructor"))
            {
                var currentUserId = _currentUserService.GetUserId();
                var courses = await _courseService.GetAllAsync(cancellationToken);
                var visible = courses.Where(c =>
                    c.Status == CourseStatus.Published || c.InstructorId == currentUserId);
                return Ok(visible);
            }

            var publishedCourses = await _courseService.GetPublishedAsync(cancellationToken);
            return Ok(publishedCourses);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var course = await _courseService.GetByIdAsync(id, cancellationToken);

            if (course is null)
                return NotFound();

            if (course.Status != CourseStatus.Published)
            {
                var isAdmin = User.Identity?.IsAuthenticated == true && User.IsInRole("Admin");
                var isOwner = User.Identity?.IsAuthenticated == true &&
                              course.InstructorId == _currentUserService.GetUserId();

                if (!isAdmin && !isOwner)
                    return NotFound();
            }

            return Ok(course);
        }

        [HttpPost]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Create(
            [FromBody] CreateCourseDto dto,
            CancellationToken cancellationToken)
        {
            var course = await _courseService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = course.Id },
                course);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateCourseDto dto,
            CancellationToken cancellationToken)
        {
             await _courseService.UpdateAsync(
                id,
                dto,
                cancellationToken);

            return NoContent();
        }

        [HttpPut("{id:guid}/publish")]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Publish(
            Guid id,
            CancellationToken cancellationToken)
        {
            await _courseService.PublishAsync(id, cancellationToken);
            return NoContent();
        }

        [HttpPut("{id:guid}/archive")]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Archive(
            Guid id,
            CancellationToken cancellationToken)
        {
            await _courseService.ArchiveAsync(id, cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            await _courseService.DeleteAsync(
                id,
                cancellationToken);

            return NoContent();
        }

        [HttpPost("{courseId:guid}/enroll")]
        [Authorize]
        public async Task<IActionResult> Enroll(
            Guid courseId,
            [FromQuery] Guid? paymentId = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var studentId = _currentUserService.GetUserId();
                var dto = new CreateEnrollmentDto
                {
                    CourseId = courseId,
                    StudentId = studentId,
                    PaymentId = paymentId ?? Guid.Empty
                };
                var enrollment = await _enrollmentService.EnrollAsync(dto, cancellationToken);
                return Ok(enrollment);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}