using EduLink.Application.DTOs.User;
using EduLink.Application.Interfaces.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Users;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        IUserService userService,
        ICurrentUserService currentUserService,
        ILogger<UsersController> logger)
    {
        _userService = userService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpGet("{userId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userService.GetByIdAsync(userId, cancellationToken);
            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get user {UserId}", userId);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("email/{email}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDto>> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userService.GetByEmailAsync(email, cancellationToken);
            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get user by email {Email}", email);
            return NotFound(new { message = ex.Message });
        }
    }


    [HttpPost("{userId:guid}/verify")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> VerifyAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _userService.VerifyAsync(userId, cancellationToken);

            _logger.LogInformation("User {UserId} verified by admin", userId);

            return Ok(new { message = "User verified successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to verify user {UserId}", userId);
            return BadRequest(new { message = ex.Message });
        }
    }


    [HttpPost("{userId:guid}/activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ActivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _userService.ActivateAsync(userId, cancellationToken);

            _logger.LogInformation("User {UserId} activated", userId);

            return Ok(new { message = "User activated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to activate user {UserId}", userId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{userId:guid}/deactivate")]
    public async Task<IActionResult> DeactivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUserId = _currentUserService.GetUserId();
            var isAdmin = _currentUserService.IsInRole("Admin");

            if (userId != currentUserId && !isAdmin)
                return Forbid();

            await _userService.DeactivateAsync(userId, cancellationToken);

            _logger.LogInformation("User {UserId} deactivated", userId);

            return Ok(new { message = "User deactivated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to deactivate user {UserId}", userId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{userId:guid}")]
    public async Task<IActionResult> DeleteAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUserId = _currentUserService.GetUserId();
            var isAdmin = _currentUserService.IsInRole("Admin");

            if (userId != currentUserId && !isAdmin)
                return Forbid();

            await _userService.DeleteAsync(userId, cancellationToken);

            _logger.LogInformation("User {UserId} deleted", userId);

            return Ok(new { message = "User deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete user {UserId}", userId);
            return BadRequest(new { message = ex.Message });
        }
    }


    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<object>> GetAllAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (page < 1)
                return BadRequest(new { message = "Page must be greater than 0" });

            if (pageSize < 1 || pageSize > 100)
                return BadRequest(new { message = "PageSize must be between 1 and 100" });

            var paginatedUsers = await _userService.GetAllPagedAsync(page, pageSize, cancellationToken);

            return Ok(new
            {
                totalCount = paginatedUsers.TotalCount,
                page = paginatedUsers.PageNumber,
                pageSize = paginatedUsers.PageSize,
                totalPages = paginatedUsers.TotalPages,
                users = paginatedUsers.Items
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get all users");
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("instructors")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyCollection<object>>> GetInstructorsAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var instructors = await _userService.GetInstructorsAsync(cancellationToken);

            return Ok(instructors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get instructors");
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("statistics/summary")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<object>> GetStatisticsAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var stats = await _userService.GetPlatformStatisticsAsync(cancellationToken);
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get user statistics");
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("search/{query}")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyCollection<UserDto>>> SearchAsync(string query, 
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var users = await _userService.SearchAsync(query, page, pageSize, cancellationToken);
            return Ok(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search users");
            return BadRequest(new { message = ex.Message });
        }
    }
}