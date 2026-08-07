using EduLink.Application.Interfaces.Services.Course;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Admin;

[Route("api/admin/courses")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminCoursesController : ControllerBase
{
    private readonly ICourseService _courseService;
    private readonly ILogger<AdminCoursesController> _logger;

    public AdminCoursesController(ICourseService courseService, ILogger<AdminCoursesController> logger)
    {
        _courseService = courseService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        try
        {
            var courses = await _courseService.GetAllAsync(cancellationToken);
            return Ok(courses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get courses");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var course = await _courseService.GetByIdAsync(id, cancellationToken);
            if (course is null) return NotFound(new { message = "Course not found." });
            return Ok(course);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get course {CourseId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/publish")]
    public async Task<IActionResult> Publish(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _courseService.PublishAsync(id, cancellationToken);
            _logger.LogInformation("Course {CourseId} published by admin", id);
            return Ok(new { message = "Course published successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish course {CourseId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _courseService.ArchiveAsync(id, cancellationToken);
            _logger.LogInformation("Course {CourseId} archived by admin", id);
            return Ok(new { message = "Course archived successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to archive course {CourseId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _courseService.DeleteAsync(id, cancellationToken);
            _logger.LogInformation("Course {CourseId} deleted by admin", id);
            return Ok(new { message = "Course deleted successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete course {CourseId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }
}
