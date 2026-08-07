using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Certificates;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BadgeController : ControllerBase
{
    private readonly ILogger<BadgeController> _logger;

    public BadgeController(ILogger<BadgeController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public ActionResult<object> GetAllAsync()
    {
        try
        {
            // TODO: Implement when BadgeService is created
            var badges = new[]
            {
                new { id = Guid.NewGuid(), name = "First Course", description = "Completed your first course" },
                new { id = Guid.NewGuid(), name = "Course Master", description = "Completed 5 courses" },
                new { id = Guid.NewGuid(), name = "Community Helper", description = "Answered 10 questions" },
                new { id = Guid.NewGuid(), name = "Instructor Pro", description = "Created 3 courses" }
            };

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
    public ActionResult<object> GetUserBadgesAsync(Guid userId)
    {
        try
        {
            // TODO: Implement when BadgeService is created
            var userBadges = new[]
            {
                new
                {
                    id = Guid.NewGuid(),
                    name = "First Course",
                    description = "Completed your first course",
                    earnedDate = DateTime.UtcNow.AddDays(-30)
                }
            };

            return Ok(userBadges);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get user badges for user {UserId}", userId);
            return BadRequest(new { message = ex.Message });
        }
    }
}