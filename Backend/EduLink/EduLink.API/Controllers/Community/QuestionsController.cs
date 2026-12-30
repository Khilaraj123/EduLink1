using EduLink.Application.DTOs.Common;
using EduLink.Application.DTOs.Community;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.Community;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Files.Aggregates;
using EduLink.Domain.SharedKernel.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.API.Controllers.Community
{
    [Route("api/questions")]
    [ApiController]
    [Authorize]
    public class QuestionsController : ControllerBase
    {
        private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".png", ".jpg", ".jpeg", ".gif", ".webp"
        };

        private const long MaxImageBytes = 10_000_000; // 10 MB

        private readonly IQuestionService _questionService;
        private readonly IApplicationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IWebHostEnvironment _environment;

        public QuestionsController(
            IQuestionService questionService,
            IApplicationDbContext dbContext,
            ICurrentUserService currentUserService,
            IWebHostEnvironment environment)
        {
            _questionService = questionService;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _environment = environment;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var questions = await _questionService.GetAllAsync(cancellationToken);
            // Global feed strictly excludes posts made inside specific communities
            var globalQuestions = questions.Where(q =>
                !string.Equals(q.ScopeType, "Community", StringComparison.OrdinalIgnoreCase) &&
                q.ScopeId == null);
            return Ok(globalQuestions);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var question = await _questionService.GetByIdAsync(id, cancellationToken);

            if (question is null)
                return NotFound();

            return Ok(question);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateQuestionDto dto,
            CancellationToken cancellationToken)
        {
            // Profile / global posts are strictly never linked to any community
            var sanitized = dto with { Scope = "Global", ScopeId = null };
            var question = await _questionService.CreateAsync(sanitized, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = question.Id },
                question);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateQuestionDto dto,
            CancellationToken cancellationToken)
        {
            var updated = await _questionService.UpdateAsync(
                id,
                dto,
                cancellationToken);

            if (updated == null)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            await  _questionService.DeleteAsync(
                id,
                cancellationToken);

            return NoContent();
        }

        [HttpPost("{id:guid}/vote")]
        public async Task<IActionResult> Vote(
            Guid id,
            [FromBody] VoteRequestDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _questionService.VoteAsync(id, dto.Value, cancellationToken);
            return Ok(result);
        }

        [HttpPost("{id:guid}/upvote")]
        public async Task<IActionResult> UpVote(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _questionService.VoteAsync(id, 1, cancellationToken);
            return Ok(result);
        }

        [HttpPost("{id:guid}/downvote")]
        public async Task<IActionResult> DownVote(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _questionService.VoteAsync(id, -1, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:guid}/vote")]
        public async Task<IActionResult> GetUserVote(
            Guid id,
            CancellationToken cancellationToken)
        {
            var vote = await _questionService.GetUserVoteAsync(id, cancellationToken);
            return Ok(new { targetId = id, userVote = vote });
        }

        [HttpGet("{id:guid}/images")]
        [AllowAnonymous]
        public async Task<ActionResult<IReadOnlyCollection<FileUploadDto>>> GetImagesAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var attachments = await _dbContext.FileAttachments
                .AsNoTracking()
                .Where(f => f.QuestionId == id)
                .OrderBy(f => f.CreatedAt)
                .Select(f => new FileUploadDto
                {
                    Id = f.Id,
                    FileName = f.Metadata.FileName,
                    Url = f.FileUrl,
                    ContentType = f.Metadata.ContentType,
                    SizeInBytes = f.Metadata.FileSize,
                    UploadedAt = f.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Ok(attachments);
        }

        [HttpPost("{id:guid}/images")]
        [RequestSizeLimit(MaxImageBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxImageBytes)]
        public async Task<ActionResult<FileUploadDto>> UploadImageAsync(
            Guid id,
            IFormFile file,
            CancellationToken cancellationToken = default)
        {
            if (file is null || file.Length == 0)
                return BadRequest(new { message = "Please select an image to upload." });

            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(extension) || !AllowedImageExtensions.Contains(extension))
                return BadRequest(new { message = "Unsupported image type. Allowed: png, jpg, jpeg, gif, webp." });

            if (file.Length > MaxImageBytes)
                return BadRequest(new { message = "Image exceeds the 10 MB limit." });

            var question = await _dbContext.Questions
                .AsNoTracking()
                .Where(q => q.Id == id)
                .Select(q => new { q.Id, q.AuthorId })
                .FirstOrDefaultAsync(cancellationToken);

            if (question is null)
                return NotFound(new { message = "Question not found." });

            var userId = _currentUserService.GetUserId();
            if (question.AuthorId != userId && !User.IsInRole("Admin"))
                return Forbid();

            var webRoot = string.IsNullOrWhiteSpace(_environment.WebRootPath)
                ? Path.Combine(_environment.ContentRootPath, "wwwroot")
                : _environment.WebRootPath;

            var targetDir = Path.Combine(webRoot, "uploads", "questions", id.ToString("N"));
            Directory.CreateDirectory(targetDir);

            var safeFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            var fullPath = Path.Combine(targetDir, safeFileName);

            await using (var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            var url = $"{Request.Scheme}://{Request.Host}/uploads/questions/{id:N}/{safeFileName}";
            var contentType = string.IsNullOrWhiteSpace(file.ContentType) ? "image/png" : file.ContentType;
            var metadata = new FileMetadata(Path.GetFileName(file.FileName), contentType, file.Length);

            var attachment = new FileAttachment(url, metadata, userId, questionId: id);
            await _dbContext.FileAttachments.AddAsync(attachment, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Ok(new FileUploadDto
            {
                Id = attachment.Id,
                FileName = attachment.Metadata.FileName,
                Url = attachment.FileUrl,
                ContentType = attachment.Metadata.ContentType,
                SizeInBytes = attachment.Metadata.FileSize,
                UploadedAt = attachment.CreatedAt
            });
        }
    }
}