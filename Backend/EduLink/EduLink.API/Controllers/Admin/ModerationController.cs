using EduLink.Application.DTOs.Admin;
using EduLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Admin;

[Route("api/admin/moderation")]
[ApiController]
[Authorize(Roles = "Admin,Moderator")]
public class ModerationController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly ILogger<ModerationController> _logger;

    public ModerationController(IAdminService adminService, ILogger<ModerationController> logger)
    {
        _adminService = adminService;
        _logger = logger;
    }

    [HttpGet("flags")]
    public async Task<IActionResult> GetFlags(
        [FromQuery] FlagStatusFilter status = FlagStatusFilter.All,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _adminService.GetContentFlagsAsync(status, page, pageSize, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get content flags");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("flags")]
    public async Task<IActionResult> CreateFlag([FromBody] CreateFlagDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "Invalid user." });

            var flag = await _adminService.CreateFlagAsync(dto, userId, cancellationToken);
            _logger.LogInformation("Content flag {FlagId} created on {TargetType}:{TargetId}", flag.Id, dto.TargetType, dto.TargetId);
            return Ok(flag);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create content flag");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("flags/{id:guid}/resolve")]
    public async Task<IActionResult> ResolveFlag(Guid id, [FromBody] ResolveFlagRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "Invalid user." });

            await _adminService.ResolveFlagAsync(id, request.Resolution, userId, cancellationToken);
            _logger.LogInformation("Content flag {FlagId} resolved by {User}", id, userId);
            return Ok(new { message = "Flag resolved successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to resolve flag {FlagId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("flags/{id:guid}/dismiss")]
    public async Task<IActionResult> DismissFlag(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "Invalid user." });

            await _adminService.DismissFlagAsync(id, userId, cancellationToken);
            _logger.LogInformation("Content flag {FlagId} dismissed by {User}", id, userId);
            return Ok(new { message = "Flag dismissed successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to dismiss flag {FlagId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("actions")]
    public async Task<IActionResult> GetActions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? action = null,
        [FromQuery] string? targetType = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _adminService.GetModerationActionsAsync(page, pageSize, action, targetType, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get moderation actions");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("actions")]
    public async Task<IActionResult> PerformAction([FromBody] PerformModerationDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "Invalid user." });

            var action = await _adminService.PerformModerationAsync(dto, userId, cancellationToken);
            _logger.LogInformation("Moderation action {ActionId} performed by {User}", action.Id, userId);
            return Ok(action);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to perform moderation action");
            return BadRequest(new { message = ex.Message });
        }
    }
}

public sealed record ResolveFlagRequest
{
    public string Resolution { get; init; } = string.Empty;
}
