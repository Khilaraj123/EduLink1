using EduLink.Application.DTOs.Community;
using EduLink.Application.Interfaces.Services.Community;
using EduLink.Domain.SharedKernel.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Community;

[Route("api/comments")]
[ApiController]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly ILogger<CommentsController> _logger;

    public CommentsController(ICommentService commentService, ILogger<CommentsController> logger)
    {
        _commentService = commentService;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetByTarget(
        [FromQuery] VoteTargetType targetType,
        [FromQuery] Guid targetId,
        CancellationToken cancellationToken)
    {
        var comments = await _commentService.GetByTargetAsync(targetType, targetId, cancellationToken);
        return Ok(comments);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(
        [FromBody] CreateCommentDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var comment = await _commentService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetByTarget), new { targetType = dto.TargetType, targetId = dto.TargetId }, comment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create comment");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateCommentDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var updated = await _commentService.UpdateAsync(id, dto, cancellationToken);
            return Ok(updated);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update comment {CommentId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            await _commentService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete comment {CommentId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }
}
