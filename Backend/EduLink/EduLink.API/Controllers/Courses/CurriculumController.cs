using EduLink.Application.DTOs.Course;
using EduLink.Application.Interfaces.Services;
using EduLink.Application.Interfaces.Services.Course;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.SharedKernel.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Courses;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CurriculumController : ControllerBase
{
    private readonly ICurriculumService _curriculumService;
    private readonly ICourseService _courseService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<CurriculumController> _logger;

    public CurriculumController(
        ICurriculumService curriculumService,
        ICourseService courseService,
        ICurrentUserService currentUserService,
        ILogger<CurriculumController> logger)
    {
        _curriculumService = curriculumService;
        _courseService = courseService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpGet("courses/{courseId:guid}/sections")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyCollection<SectionDto>>> GetSectionsAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var course = await _courseService.GetByIdAsync(courseId, cancellationToken);
            if (course is null)
                return NotFound(new { message = "Course not found." });

            if (course.Status != CourseStatus.Published)
            {
                var isAdmin = User.Identity?.IsAuthenticated == true && User.IsInRole("Admin");
                var isOwner = User.Identity?.IsAuthenticated == true &&
                              course.InstructorId == _currentUserService.GetUserId();

                if (!isAdmin && !isOwner)
                    return NotFound(new { message = "Course not found." });
            }

            var sections = await _curriculumService.GetSectionsAsync(courseId, cancellationToken);
            return Ok(sections);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get sections for course {CourseId}", courseId);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("courses/{courseId:guid}/sections")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<SectionDto>> AddSectionAsync(
        Guid courseId,
        CreateSectionDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var section = await _curriculumService.AddSectionAsync(
                courseId,
                request,
                cancellationToken);

            _logger.LogInformation(
                "Section '{Title}' added to course {CourseId}",
                request.Title,
                courseId);

            return Ok(section);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add section to course {CourseId}", courseId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("sections/{sectionId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<SectionDto>> UpdateSectionAsync(
        Guid sectionId,
        UpdateSectionDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var section = await _curriculumService.UpdateSectionAsync(
                sectionId,
                request,
                cancellationToken);

            _logger.LogInformation("Section {SectionId} updated", sectionId);

            return Ok(section);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to update section {SectionId}", sectionId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("sections/{sectionId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> DeleteSectionAsync(
        Guid sectionId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _curriculumService.DeleteSectionAsync(sectionId, cancellationToken);

            _logger.LogInformation("Section {SectionId} deleted", sectionId);

            return Ok(new { message = "Section deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to delete section {SectionId}", sectionId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("sections/{sectionId:guid}/lessons")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<LessonDto>> AddLessonAsync(
        Guid sectionId,
        CreateLessonDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var lesson = await _curriculumService.AddLessonAsync(
                sectionId,
                request,
                cancellationToken);

            _logger.LogInformation(
                "Lesson '{Title}' added to section {SectionId}",
                request.Title,
                sectionId);

            return Ok(lesson);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add lesson to section {SectionId}", sectionId);
            return BadRequest(new { message = ex.Message });
        }
    }


    [HttpPut("lessons/{lessonId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<LessonDto>> UpdateLessonAsync(
        Guid lessonId,
        UpdateLessonDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var lesson = await _curriculumService.UpdateLessonAsync(
                lessonId,
                request,
                cancellationToken);

            _logger.LogInformation("Lesson {LessonId} updated", lessonId);

            return Ok(lesson);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to update lesson {LessonId}", lessonId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("lessons/{lessonId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> DeleteLessonAsync(
        Guid lessonId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _curriculumService.DeleteLessonAsync(lessonId, cancellationToken);

            _logger.LogInformation("Lesson {LessonId} deleted", lessonId);

            return Ok(new { message = "Lesson deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to delete lesson {LessonId}", lessonId);
            return BadRequest(new { message = ex.Message });
        }
    }
}