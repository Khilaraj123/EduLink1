using EduLink.Application.DTOs.User;
using EduLink.Application.Interfaces.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Admin;

[Route("api/admin/users")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminUsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<AdminUsersController> _logger;

    public AdminUsersController(IUserService userService, ILogger<AdminUsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        try
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var users = await _userService.SearchAsync(search, page, pageSize, cancellationToken);
                return Ok(new { items = users.Items, totalCount = users.TotalCount, page, pageSize });
            }

            var allUsers = await _userService.GetAllPagedAsync(page, pageSize, cancellationToken);
            return Ok(new { items = allUsers.Items, totalCount = allUsers.TotalCount, page, pageSize });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get users");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userService.GetByIdAsync(id, cancellationToken);
            if (user is null) return NotFound(new { message = "User not found." });
            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get user {UserId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _userService.ActivateAsync(id, cancellationToken);
            _logger.LogInformation("User {UserId} activated by admin", id);
            return Ok(new { message = "User activated successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to activate user {UserId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _userService.DeactivateAsync(id, cancellationToken);
            _logger.LogInformation("User {UserId} deactivated by admin", id);
            return Ok(new { message = "User deactivated successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to deactivate user {UserId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/verify")]
    public async Task<IActionResult> Verify(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _userService.VerifyAsync(id, cancellationToken);
            _logger.LogInformation("User {UserId} verified by admin", id);
            return Ok(new { message = "User verified successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to verify user {UserId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _userService.DeleteAsync(id, cancellationToken);
            _logger.LogInformation("User {UserId} deleted by admin", id);
            return Ok(new { message = "User deleted successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete user {UserId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:guid}/activity")]
    public async Task<IActionResult> GetActivity(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var activity = await _userService.GetUserActivityAsync(id, cancellationToken);
            return Ok(activity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get activity for user {UserId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:guid}/statistics")]
    public async Task<IActionResult> GetStatistics(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var stats = await _userService.GetUserStatisticsAsync(id, cancellationToken);
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get statistics for user {UserId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("platform-statistics")]
    public async Task<IActionResult> GetPlatformStatistics(CancellationToken cancellationToken = default)
    {
        try
        {
            var stats = await _userService.GetPlatformStatisticsAsync(cancellationToken);
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get platform statistics");
            return BadRequest(new { message = ex.Message });
        }
    }
}
