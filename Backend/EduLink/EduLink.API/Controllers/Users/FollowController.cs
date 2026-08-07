using EduLink.Application.Interfaces.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Users;

[Route("api/follow")]
[ApiController]
[Authorize]
public sealed class FollowController : ControllerBase
{
    private readonly IFollowService _followService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<FollowController> _logger;

    public FollowController(
        IFollowService followService,
        ICurrentUserService currentUserService,
        ILogger<FollowController> logger)
    {
        _followService = followService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpPost("{userId:guid}/follow")]
    public async Task<IActionResult> FollowAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUserId = _currentUserService.GetUserId();
            if (userId == currentUserId)
                return BadRequest(new { message = "You cannot follow yourself" });

            await _followService.FollowAsync(currentUserId, userId, cancellationToken);
            _logger.LogInformation("User {FollowerId} followed {FollowingId}", currentUserId, userId);
            return Ok(new { message = "User followed successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to follow user {UserId}", userId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{userId:guid}/unfollow")]
    public async Task<IActionResult> UnfollowAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUserId = _currentUserService.GetUserId();
            if (userId == currentUserId)
                return BadRequest(new { message = "You cannot unfollow yourself" });

            await _followService.UnfollowAsync(currentUserId, userId, cancellationToken);
            _logger.LogInformation("User {FollowerId} unfollowed {FollowingId}", currentUserId, userId);
            return Ok(new { message = "User unfollowed successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to unfollow user {UserId}", userId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{userId:guid}/is-following")]
    public async Task<ActionResult<object>> IsFollowingAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUserId = _currentUserService.GetUserId();
            var isFollowing = await _followService.IsFollowingAsync(currentUserId, userId, cancellationToken);
            return Ok(new { userId, isFollowing });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to check following status for user {UserId}", userId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{userId:guid}/follower-count")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> GetFollowerCountAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var followerCount = await _followService.GetFollowerCountAsync(userId, cancellationToken);
            var followingCount = await _followService.GetFollowingCountAsync(userId, cancellationToken);
            return Ok(new { userId, followerCount, followingCount });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get follower count");
            return BadRequest(new { message = ex.Message });
        }
    }
}