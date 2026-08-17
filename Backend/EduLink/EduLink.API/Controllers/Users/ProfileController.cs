using EduLink.Application.DTOs.User;
using EduLink.Application.Interfaces.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Users;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(
        IUserService userService,
        ICurrentUserService currentUserService,
        ILogger<ProfileController> logger)
    {
        _userService = userService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetMyProfileAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var userId = _currentUserService.GetUserId();
            var user = await _userService.GetByIdAsync(userId, cancellationToken);

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get current user profile");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{userId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> GetProfileByIdAsync(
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
            _logger.LogWarning(ex, "Failed to get profile for user {UserId}", userId);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("me")]
    public async Task<ActionResult<UserDto>> UpdateMyProfileAsync(
        UpdateUserDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var userId = _currentUserService.GetUserId();
            var user = await _userService.UpdateProfileAsync(userId, request, cancellationToken);

            _logger.LogInformation("User {UserId} updated their profile", userId);

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update user profile");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{userId:guid}/public")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> GetPublicProfileAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userService.GetByIdAsync(userId, cancellationToken);

            return Ok(new
            {
                userId = user.Id,
                fullName = user.FullName,
                email = user.Email,
                avatarUrl = user.AvatarUrl,
                isVerified = user.IsVerified,
                createdAt = user.CreatedAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get public profile for user {UserId}", userId);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("search/{query}")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> SearchAsync(
        string query,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
                return BadRequest(new { message = "Search query must be at least 2 characters" });

            var results = await _userService.SearchAsync(query, page, pageSize, cancellationToken);

            return Ok(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search users");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{userId:guid}/activity")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> GetUserActivityAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var activity = await _userService.GetUserActivityAsync(userId, cancellationToken);
            return Ok(activity);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get user activity for {UserId}", userId);
            return NotFound(new { message = ex.Message });
        }
    }
}