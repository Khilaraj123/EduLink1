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

[Route("api/submission")]
[ApiController]
[Authorize]
public class SubmissionsController : ControllerBase
{
    private readonly ISubmissionService _submissionService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IApplicationDbContext _dbContext;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<SubmissionsController> _logger;

    public SubmissionsController(
        ISubmissionService submissionService,
        ICurrentUserService currentUserService,
        IApplicationDbContext dbContext,
        IWebHostEnvironment environment,
        ILogger<SubmissionsController> logger)
    {
        _submissionService = submissionService;
        _currentUserService = currentUserService;
        _dbContext = dbContext;
        _environment = environment;
        _logger = logger;
    }

    private async Task<bool> CanManageAssignmentAsync(Guid assignmentId, CancellationToken cancellationToken)
    {
        if (User.IsInRole("Admin")) return true;
        var userId = _currentUserService.GetUserId();
        return await _dbContext.Assignments
            .AsNoTracking()
            .Where(a => a.Id == assignmentId)
            .Join(
                _dbContext.Classrooms.AsNoTracking(),
                a => a.ClassroomId,
                c => c.Id,
                (_, c) => c.InstructorId)
            .AnyAsync(instructorId => instructorId == userId, cancellationToken);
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
            if (submission.StudentId != currentUserId && !await CanManageAssignmentAsync(submission.AssignmentId, cancellationToken))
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
            if (!await CanManageAssignmentAsync(assignmentId, cancellationToken))
                return Forbid();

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
            var existing = await _submissionService.GetByIdAsync(submissionId, cancellationToken);
            if (!await CanManageAssignmentAsync(existing.AssignmentId, cancellationToken))
                return Forbid();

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
            if (submission.StudentId != currentUserId && !await CanManageAssignmentAsync(submission.AssignmentId, cancellationToken))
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

    [HttpGet("{submissionId:guid}/attachments")]
    public async Task<ActionResult<IReadOnlyCollection<FileUploadDto>>> GetAttachmentsAsync(
        Guid submissionId,
        CancellationToken cancellationToken = default)
    {
        var submission = await _submissionService.GetByIdAsync(submissionId, cancellationToken);
        var currentUserId = _currentUserService.GetUserId();
        if (submission.StudentId != currentUserId && !await CanManageAssignmentAsync(submission.AssignmentId, cancellationToken))
            return Forbid();

        var attachments = await _dbContext.FileAttachments
            .AsNoTracking()
            .Where(f => f.SubmissionId == submissionId)
            .OrderBy(f => f.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(attachments.Select(AssignmentAttachmentStorage.ToDto).ToList());
    }

    [HttpPost("{submissionId:guid}/attachments")]
    [Authorize(Roles = "Student")]
    [RequestSizeLimit(AssignmentAttachmentStorage.MaxAttachmentBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = AssignmentAttachmentStorage.MaxAttachmentBytes)]
    public async Task<ActionResult<FileUploadDto>> UploadAttachmentAsync(
        Guid submissionId,
        IFormFile file,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "Please select a file to upload." });

        SubmissionDto submission;
        try
        {
            submission = await _submissionService.GetByIdAsync(submissionId, cancellationToken);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }

        var currentUserId = _currentUserService.GetUserId();
        if (submission.StudentId != currentUserId)
            return Forbid();

        try
        {
            var (url, metadata) = await AssignmentAttachmentStorage.SaveFileAsync(
                _environment, Request, file, "submissions", submissionId, cancellationToken);

            var attachment = new FileAttachment(url, metadata, currentUserId, submissionId: submissionId);
            await _dbContext.FileAttachments.AddAsync(attachment, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Ok(AssignmentAttachmentStorage.ToDto(attachment));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}