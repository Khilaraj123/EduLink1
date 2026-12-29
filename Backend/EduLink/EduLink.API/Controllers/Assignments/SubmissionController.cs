using EduLink.Application.DTOs.Assignment;
using EduLink.Application.Interfaces.Services.Assignment;
using EduLink.Application.Interfaces.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Assignments;

[Route("api/submission")]
[ApiController]
[Authorize]
public class SubmissionsController : ControllerBase
{
    private readonly ISubmissionService _submissionService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<SubmissionsController> _logger;

    public SubmissionsController(
        ISubmissionService submissionService,
        ICurrentUserService currentUserService,
        ILogger<SubmissionsController> logger)
    {
        _submissionService = submissionService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpGet("{submissionId:guid}", Name = "GetSubmissionById")]
    public async Task<ActionResult<SubmissionDto>> GetByIdAsync(
        Guid submissionId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var submission = await _submissionService.GetByIdAsync(submissionId, cancellationToken);
            var currentUserId = _currentUserService.GetUserId();
            if (submission.StudentId != currentUserId && !User.IsInRole("Instructor") && !User.IsInRole("Admin"))
                return Forbid();

            return Ok(submission);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get submission {SubmissionId}", submissionId);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("assignment/{assignmentId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<IReadOnlyCollection<SubmissionDto>>> GetByAssignmentIdAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var submissions = await _submissionService.GetByAssignmentIdAsync(
                assignmentId,
                cancellationToken);

            return Ok(submissions);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get submissions for assignment {AssignmentId}", assignmentId);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("my-submission/{assignmentId:guid}")]
    public async Task<ActionResult<SubmissionDto>> GetMySubmissionAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var userId = _currentUserService.GetUserId();

            var submission = await _submissionService.GetByStudentAndAssignmentAsync(
                userId,
                assignmentId,
                cancellationToken);

            return Ok(submission);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get user submission for assignment {AssignmentId}", assignmentId);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("submit")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<SubmissionDto>> SubmitAsync(
        CreateSubmissionDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var submission = await _submissionService.SubmitAsync(request, cancellationToken);

            _logger.LogInformation(
                "User submitted assignment {AssignmentId}",
                request.AssignmentId);

            return CreatedAtRoute(
                "GetSubmissionById",
                new { submissionId = submission.Id },
                submission);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to submit assignment");
            return BadRequest(new { message = ex.Message });
        }
    }


    [HttpPost("{submissionId:guid}/grade")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<SubmissionDto>> GradeAsync(
        Guid submissionId,
        GradeSubmissionDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var submission = await _submissionService.GradeAsync(submissionId, request, cancellationToken);

            _logger.LogInformation(
                "Submission {SubmissionId} graded with score {Score}",
                submissionId,
                request.Score);

            return Ok(submission);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to grade submission {SubmissionId}", submissionId);
            return BadRequest(new { message = ex.Message });
        }
    }

  
    [HttpGet("{submissionId:guid}/download")]
    public async Task<IActionResult> DownloadAsync(
        Guid submissionId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var submission = await _submissionService.GetByIdAsync(submissionId, cancellationToken);
            var currentUserId = _currentUserService.GetUserId();
            if (submission.StudentId != currentUserId && !User.IsInRole("Instructor") && !User.IsInRole("Admin"))
                return Forbid();

            if (string.IsNullOrEmpty(submission.TextContent))
                return BadRequest(new { message = "No submission content available for download" });

            var fileBytes = System.Text.Encoding.UTF8.GetBytes(submission.TextContent);
            var fileName = $"submission-{submissionId}.txt";

            return File(fileBytes, "text/plain", fileName);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to download submission {SubmissionId}", submissionId);
            return NotFound(new { message = ex.Message });
        }
    }
}