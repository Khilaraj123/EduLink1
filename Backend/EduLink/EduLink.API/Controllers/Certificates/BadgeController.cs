using EduLink.Application.Interfaces.Services.Certificate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Certificates;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BadgeController : ControllerBase
{
    private readonly IBadgeService _badgeService;
    private readonly ILogger<BadgeController> _logger;

    public BadgeController(IBadgeService badgeService, ILogger<BadgeController> logger)
    {
        _badgeService = badgeService;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<object>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var badges = await _badgeService.GetAllBadgeDefinitionsAsync(cancellationToken);
            return Ok(badges);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get badges");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("user/{userId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> GetUserBadgesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var userBadges = await _badgeService.GetUserBadgesAsync(userId, cancellationToken);
            return Ok(userBadges);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get user badges for user {UserId}", userId);
            return BadRequest(new { message = ex.Message });
        }
    }
}