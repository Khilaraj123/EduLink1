using EduLink.Application.DTOs.Assignment;
using EduLink.Application.Interfaces.Services.Assignment;
using EduLink.Application.Interfaces.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Assignments;

[Route("api/assignment")]
[ApiController]
[Authorize]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _assignmentService;
    private readonly ISubmissionService _submissionService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AssignmentsController> _logger;

    public AssignmentsController(
        IAssignmentService assignmentService,
        ISubmissionService submissionService,
        ICurrentUserService currentUserService,
        ILogger<AssignmentsController> logger)
    {
        _assignmentService = assignmentService;
        _submissionService = submissionService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// Get assignment by ID
    /// </summary>
    /// <param name="assignmentId">Assignment ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Assignment details</returns>
    [HttpGet("{assignmentId:guid}", Name = "GetAssignmentById")]
    public async Task<ActionResult<AssignmentDto>> GetByIdAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var assignment = await _assignmentService.GetByIdAsync(assignmentId, cancellationToken);
            return Ok(assignment);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get assignment {AssignmentId}", assignmentId);
            return NotFound(new { message = ex.Message });
        }
    }


    [HttpGet("classroom/{classroomId:guid}")]
    public async Task<ActionResult<IReadOnlyCollection<AssignmentDto>>> GetByClassroomIdAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var assignments = await _assignmentService.GetByClassroomIdAsync(
                classroomId,
                cancellationToken);

            return Ok(assignments);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get assignments for classroom {ClassroomId}", classroomId);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<AssignmentDto>> CreateAsync(
        CreateAssignmentDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var assignment = await _assignmentService.CreateAsync(request, cancellationToken);

            _logger.LogInformation(
                "Assignment '{Title}' created for classroom {ClassroomId}",
                request.Title,
                request.ClassroomId);

            return CreatedAtRoute(
                "GetAssignmentById",
                new { assignmentId = assignment.Id },
                assignment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create assignment");
            return BadRequest(new { message = ex.Message });
        }
    }


    [HttpPut("{assignmentId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<AssignmentDto>> UpdateAsync(
        Guid assignmentId,
        UpdateAssignmentDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var assignment = await _assignmentService.UpdateAsync(assignmentId, request, cancellationToken);

            _logger.LogInformation("Assignment {AssignmentId} updated", assignmentId);

            return Ok(assignment);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to update assignment {AssignmentId}", assignmentId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{assignmentId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> DeleteAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _assignmentService.DeleteAsync(assignmentId, cancellationToken);

            _logger.LogInformation("Assignment {AssignmentId} deleted", assignmentId);

            return Ok(new { message = "Assignment deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to delete assignment {AssignmentId}", assignmentId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{assignmentId:guid}/details")]
    public async Task<ActionResult<object>> GetDetailsAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var assignment = await _assignmentService.GetByIdAsync(assignmentId, cancellationToken);
            var submissionsCount = await _submissionService.GetSubmissionCountByAssignmentIdAsync(assignmentId, cancellationToken);

            return Ok(new
            {
                assignment.Id,
                assignment.Title,
                assignment.Description,
                assignment.DueDate,
                assignment.MaxScore,
                assignment.CreatedAt,
                submissionsCount = submissionsCount
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get assignment details {AssignmentId}", assignmentId);
            return NotFound(new { message = ex.Message });
        }
    }
}