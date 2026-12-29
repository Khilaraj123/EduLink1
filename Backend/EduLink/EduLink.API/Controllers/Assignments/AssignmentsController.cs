using EduLink.Application.DTOs.Assignment;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.Assignment;
using EduLink.Application.Interfaces.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.API.Controllers.Assignments;

[Route("api/assignment")]
[ApiController]
[Authorize]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _assignmentService;
    private readonly ISubmissionService _submissionService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IApplicationDbContext _dbContext;
    private readonly ILogger<AssignmentsController> _logger;

    public AssignmentsController(
        IAssignmentService assignmentService,
        ISubmissionService submissionService,
        ICurrentUserService currentUserService,
        IApplicationDbContext dbContext,
        ILogger<AssignmentsController> logger)
    {
        _assignmentService = assignmentService;
        _submissionService = submissionService;
        _currentUserService = currentUserService;
        _dbContext = dbContext;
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

    [HttpGet("{assignmentId:guid}/rubric")]
    public async Task<ActionResult<IReadOnlyCollection<RubricCriterionDto>>> GetRubricAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default)
    {
        var criteria = await _dbContext.RubricCriteria
            .AsNoTracking()
            .Where(c => c.AssignmentId == assignmentId)
            .OrderBy(c => c.OrderIndex)
            .Select(c => new RubricCriterionDto
            {
                Id = c.Id,
                AssignmentId = c.AssignmentId,
                Title = c.Title,
                Description = c.Description,
                MaxPoints = c.MaxPoints,
                OrderIndex = c.OrderIndex
            })
            .ToListAsync(cancellationToken);

        return Ok(criteria);
    }

    [HttpPost("{assignmentId:guid}/rubric")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<RubricCriterionDto>> AddRubricCriterionAsync(
        Guid assignmentId,
        [FromBody] CreateRubricCriterionDto request,
        CancellationToken cancellationToken = default)
    {
        var assignment = await _dbContext.Assignments
            .Include(a => a.RubricCriteria)
            .FirstOrDefaultAsync(a => a.Id == assignmentId, cancellationToken);

        if (assignment is null)
            return NotFound(new { message = $"Assignment {assignmentId} not found." });

        var criterion = assignment.AddRubricCriterion(
            request.Title, request.Description, request.MaxPoints, request.OrderIndex);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new RubricCriterionDto
        {
            Id = criterion.Id,
            AssignmentId = criterion.AssignmentId,
            Title = criterion.Title,
            Description = criterion.Description,
            MaxPoints = criterion.MaxPoints,
            OrderIndex = criterion.OrderIndex
        });
    }

    [HttpDelete("{assignmentId:guid}/rubric/{criterionId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> RemoveRubricCriterionAsync(
        Guid assignmentId,
        Guid criterionId,
        CancellationToken cancellationToken = default)
    {
        var assignment = await _dbContext.Assignments
            .Include(a => a.RubricCriteria)
            .FirstOrDefaultAsync(a => a.Id == assignmentId, cancellationToken);

        if (assignment is null)
            return NotFound(new { message = $"Assignment {assignmentId} not found." });

        assignment.RemoveRubricCriterion(criterionId);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPut("{assignmentId:guid}/resubmission")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> ConfigureResubmissionAsync(
        Guid assignmentId,
        [FromBody] ConfigureResubmissionDto request,
        CancellationToken cancellationToken = default)
    {
        var assignment = await _dbContext.Assignments
            .FirstOrDefaultAsync(a => a.Id == assignmentId, cancellationToken);

        if (assignment is null)
            return NotFound(new { message = $"Assignment {assignmentId} not found." });

        assignment.ConfigureResubmission(request.AllowResubmission, request.MaxAttempts);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new { assignment.AllowResubmission, assignment.MaxAttempts });
    }

    [HttpPost("{assignmentId:guid}/submissions/{submissionId:guid}/grade-rubric")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> GradeWithRubricAsync(
        Guid assignmentId,
        Guid submissionId,
        [FromBody] RubricGradeRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var assignment = await _dbContext.Assignments
            .Include(a => a.RubricCriteria)
            .Include(a => a.Submissions)
            .ThenInclude(s => s.CriterionScores)
            .FirstOrDefaultAsync(a => a.Id == assignmentId, cancellationToken);

        if (assignment is null)
            return NotFound(new { message = $"Assignment {assignmentId} not found." });

        var submission = assignment.Submissions.FirstOrDefault(s => s.Id == submissionId);
        if (submission is null)
            return NotFound(new { message = $"Submission {submissionId} not found." });

        submission.GradeWithRubric(
            assignment.RubricCriteria,
            request.Scores.Select(s => (s.CriterionId, s.Points, s.Comment)).ToList(),
            request.Feedback);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new { submission.Id, submission.Score, submission.Feedback });
    }
}