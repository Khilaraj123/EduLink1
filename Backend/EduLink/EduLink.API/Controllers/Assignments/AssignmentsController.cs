using EduLink.Application.DTOs.Assignment;
using EduLink.Application.DTOs.Common;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.Assignment;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Files.Aggregates;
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
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<AssignmentsController> _logger;

    public AssignmentsController(
        IAssignmentService assignmentService,
        ISubmissionService submissionService,
        ICurrentUserService currentUserService,
        IApplicationDbContext dbContext,
        IWebHostEnvironment environment,
        ILogger<AssignmentsController> logger)
    {
        _assignmentService = assignmentService;
        _submissionService = submissionService;
        _currentUserService = currentUserService;
        _dbContext = dbContext;
        _environment = environment;
        _logger = logger;
    }

    private async Task<bool> CanManageClassroomAsync(Guid classroomId, CancellationToken cancellationToken)
    {
        if (User.IsInRole("Admin")) return true;
        var userId = _currentUserService.GetUserId();
        return await _dbContext.Classrooms
            .AsNoTracking()
            .AnyAsync(c => c.Id == classroomId && c.InstructorId == userId, cancellationToken);
    }

    private async Task<bool> CanViewClassroomAsync(Guid classroomId, CancellationToken cancellationToken)
    {
        if (await CanManageClassroomAsync(classroomId, cancellationToken)) return true;
        var userId = _currentUserService.GetUserId();
        return await _dbContext.ClassroomMembers
            .AsNoTracking()
            .AnyAsync(m => m.ClassroomId == classroomId && m.UserId == userId, cancellationToken);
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
            if (!await CanViewClassroomAsync(assignment.ClassroomId, cancellationToken))
                return Forbid();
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
            if (!await CanViewClassroomAsync(classroomId, cancellationToken))
                return Forbid();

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
            if (!await CanManageClassroomAsync(request.ClassroomId, cancellationToken))
                return Forbid();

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
            var existing = await _assignmentService.GetByIdAsync(assignmentId, cancellationToken);
            if (!await CanManageClassroomAsync(existing.ClassroomId, cancellationToken))
                return Forbid();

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
            var existing = await _assignmentService.GetByIdAsync(assignmentId, cancellationToken);
            if (!await CanManageClassroomAsync(existing.ClassroomId, cancellationToken))
                return Forbid();

            // Remove associated FileAttachments (including soft-deleted) so FK constraints do not block deletion
            var attachments = await _dbContext.FileAttachments
                .IgnoreQueryFilters()
                .Where(f => f.AssignmentId == assignmentId)
                .ToListAsync(cancellationToken);
            if (attachments.Count > 0)
            {
                _dbContext.FileAttachments.RemoveRange(attachments);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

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
            if (!await CanViewClassroomAsync(assignment.ClassroomId, cancellationToken))
                return Forbid();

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
        var assignmentClassroomId = await _dbContext.Assignments
            .AsNoTracking()
            .Where(a => a.Id == assignmentId)
            .Select(a => (Guid?)a.ClassroomId)
            .FirstOrDefaultAsync(cancellationToken);

        if (assignmentClassroomId is null)
            return NotFound(new { message = $"Assignment {assignmentId} not found." });

        if (!await CanViewClassroomAsync(assignmentClassroomId.Value, cancellationToken))
            return Forbid();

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

        if (!await CanManageClassroomAsync(assignment.ClassroomId, cancellationToken))
            return Forbid();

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

        if (!await CanManageClassroomAsync(assignment.ClassroomId, cancellationToken))
            return Forbid();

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

        if (!await CanManageClassroomAsync(assignment.ClassroomId, cancellationToken))
            return Forbid();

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

        if (!await CanManageClassroomAsync(assignment.ClassroomId, cancellationToken))
            return Forbid();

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

    [HttpGet("{assignmentId:guid}/attachments")]
    public async Task<ActionResult<IReadOnlyCollection<FileUploadDto>>> GetAttachmentsAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default)
    {
        var assignmentClassroomId = await _dbContext.Assignments
            .AsNoTracking()
            .Where(a => a.Id == assignmentId)
            .Select(a => (Guid?)a.ClassroomId)
            .FirstOrDefaultAsync(cancellationToken);

        if (assignmentClassroomId is null)
            return NotFound(new { message = $"Assignment {assignmentId} not found." });

        if (!await CanViewClassroomAsync(assignmentClassroomId.Value, cancellationToken))
            return Forbid();

        var attachments = await _dbContext.FileAttachments
            .AsNoTracking()
            .Where(f => f.AssignmentId == assignmentId)
            .OrderBy(f => f.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(attachments.Select(AssignmentAttachmentStorage.ToDto).ToList());
    }

    [HttpPost("{assignmentId:guid}/attachments")]
    [Authorize(Roles = "Instructor,Admin")]
    [RequestSizeLimit(AssignmentAttachmentStorage.MaxAttachmentBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = AssignmentAttachmentStorage.MaxAttachmentBytes)]
    public async Task<ActionResult<FileUploadDto>> UploadAttachmentAsync(
        Guid assignmentId,
        IFormFile file,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "Please select a file to upload." });

        var assignmentClassroomId = await _dbContext.Assignments
            .AsNoTracking()
            .Where(a => a.Id == assignmentId)
            .Select(a => (Guid?)a.ClassroomId)
            .FirstOrDefaultAsync(cancellationToken);
        if (assignmentClassroomId is null)
            return NotFound(new { message = $"Assignment {assignmentId} not found." });

        if (!await CanManageClassroomAsync(assignmentClassroomId.Value, cancellationToken))
            return Forbid();

        try
        {
            var (url, metadata) = await AssignmentAttachmentStorage.SaveFileAsync(
                _environment, Request, file, "assignments", assignmentId, cancellationToken);

            var userId = _currentUserService.GetUserId();
            var attachment = new FileAttachment(url, metadata, userId, assignmentId: assignmentId);
            await _dbContext.FileAttachments.AddAsync(attachment, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Ok(AssignmentAttachmentStorage.ToDto(attachment));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{assignmentId:guid}/attachments/{attachmentId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> DeleteAttachmentAsync(
        Guid assignmentId,
        Guid attachmentId,
        CancellationToken cancellationToken = default)
    {
        var attachment = await _dbContext.FileAttachments
            .FirstOrDefaultAsync(f => f.Id == attachmentId && f.AssignmentId == assignmentId, cancellationToken);

        if (attachment is null)
            return NotFound(new { message = "Attachment not found." });

        var assignmentClassroomId = await _dbContext.Assignments
            .AsNoTracking()
            .Where(a => a.Id == assignmentId)
            .Select(a => (Guid?)a.ClassroomId)
            .FirstOrDefaultAsync(cancellationToken);
        if (assignmentClassroomId is null || !await CanManageClassroomAsync(assignmentClassroomId.Value, cancellationToken))
            return Forbid();

        attachment.Delete(_currentUserService.GetUserId());
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}