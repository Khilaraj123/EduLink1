using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Courses;

[Route("api/course-analytics")]
[ApiController]
[Authorize]
public class CourseAnalyticsController : ControllerBase
{
    private readonly ICourseRepository _courseRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<CourseAnalyticsController> _logger;

    public CourseAnalyticsController(
        ICourseRepository courseRepository,
        IEnrollmentRepository enrollmentRepository,
        ICurrentUserService currentUserService,
        ILogger<CourseAnalyticsController> logger)
    {
        _courseRepository = courseRepository;
        _enrollmentRepository = enrollmentRepository;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpGet("courses/{courseId:guid}/statistics")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<object>> GetCourseStatisticsAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var course = await _courseRepository.GetByIdAsync(courseId, cancellationToken);
            if (course == null)
                return NotFound(new { message = "Course not found" });

            var enrollments = await _enrollmentRepository.GetByCourseIdAsync(
                courseId,
                cancellationToken);

            var completedCount = enrollments.Count(e => e.IsCompleted);
            var averageProgress = enrollments.Any()
                ? enrollments.Average(e => e.ProgressPercent)
                : 0;

            _logger.LogInformation("Retrieved statistics for course {CourseId}", courseId);

            return Ok(new
            {
                courseId,
                courseName = course.Title,
                totalEnrollments = enrollments.Count,
                completedEnrollments = completedCount,
                completionRate = enrollments.Count > 0
                    ? Math.Round((decimal)completedCount / enrollments.Count * 100, 2)
                    : 0,
                averageProgress = Math.Round(averageProgress, 2),
                activeStudents = enrollments.Count(e => !e.IsCompleted)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get course statistics for {CourseId}", courseId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("courses/{courseId:guid}/student-progress")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<object>> GetStudentProgressAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var enrollments = await _enrollmentRepository.GetByCourseIdAsync(
                courseId,
                cancellationToken);

            var studentProgress = enrollments
                .OrderByDescending(e => e.ProgressPercent)
                .Select(e => new
                {
                    studentId = e.StudentId,
                    enrollmentId = e.Id,
                    progressPercent = e.ProgressPercent,
                    isCompleted = e.IsCompleted,
                    enrolledAt = e.EnrolledAt,
                    completedAt = e.CompletedAt
                })
                .ToList();

            _logger.LogInformation(
                "Retrieved student progress for course {CourseId}",
                courseId);

            return Ok(new
            {
                courseId,
                totalStudents = studentProgress.Count,
                students = studentProgress
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get student progress for course {CourseId}", courseId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("instructor/dashboard")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<object>> GetInstructorDashboardAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var instructorId = _currentUserService.GetUserId();

            var courses = await _courseRepository.GetInstructorCoursesAsync(
                instructorId,
                cancellationToken);

            var totalEnrollments = 0;
            var totalCompletions = 0;

            foreach (var course in courses)
            {
                var enrollments = await _enrollmentRepository.GetByCourseIdAsync(
                    course.Id,
                    cancellationToken);

                totalEnrollments += enrollments.Count;
                totalCompletions += enrollments.Count(e => e.IsCompleted);
            }

            _logger.LogInformation("Retrieved dashboard for instructor {InstructorId}", instructorId);

            return Ok(new
            {
                instructorId,
                coursesCreated = courses.Count,
                publishedCourses = courses.Count(c => c.Status == Domain.SharedKernel.Enums.CourseStatus.Published),
                totalStudents = totalEnrollments,
                totalCompletions,
                completionRate = totalEnrollments > 0
                    ? Math.Round((decimal)totalCompletions / totalEnrollments * 100, 2)
                    : 0
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get instructor dashboard");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("student/dashboard")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<object>> GetStudentDashboardAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var studentId = _currentUserService.GetUserId();

            var enrollments = await _enrollmentRepository.GetByStudentIdAsync(
                studentId,
                cancellationToken);

            var completedCount = enrollments.Count(e => e.IsCompleted);
            var inProgressCount = enrollments.Count(e => !e.IsCompleted);
            var averageProgress = enrollments.Any()
                ? enrollments.Average(e => e.ProgressPercent)
                : 0;

            _logger.LogInformation("Retrieved dashboard for student {StudentId}", studentId);

            return Ok(new
            {
                studentId,
                enrolledCourses = enrollments.Count,
                completedCourses = completedCount,
                inProgressCourses = inProgressCount,
                averageProgress = Math.Round(averageProgress, 2),
                enrollments = enrollments
                    .Select(e => new
                    {
                        enrollmentId = e.Id,
                        courseId = e.CourseId,
                        progressPercent = e.ProgressPercent,
                        isCompleted = e.IsCompleted,
                        enrolledAt = e.EnrolledAt
                    })
                    .ToList()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get student dashboard");
            return BadRequest(new { message = ex.Message });
        }
    }


    [HttpGet("courses/{courseId:guid}/enrollment-trends")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<object>> GetEnrollmentTrendsAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var enrollments = await _enrollmentRepository.GetByCourseIdAsync(
                courseId,
                cancellationToken);

            var enrollmentsByDate = enrollments
                .GroupBy(e => e.EnrolledAt.Date)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    date = g.Key,
                    enrollments = g.Count()
                })
                .ToList();

            _logger.LogInformation(
                "Retrieved enrollment trends for course {CourseId}",
                courseId);

            return Ok(new
            {
                courseId,
                totalEnrollments = enrollments.Count,
                enrollmentsByDate
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get enrollment trends for course {CourseId}", courseId);
            return BadRequest(new { message = ex.Message });
        }
    }
}