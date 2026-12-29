using EduLink.Application.Interfaces.Services.Community;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Community;

[Route("api/reputation")]
[ApiController]
public class ReputationController : ControllerBase
{
    private readonly IReputationService _reputationService;

    public ReputationController(IReputationService reputationService)
    {
        _reputationService = reputationService;
    }

    [HttpGet("users/{userId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetUserSummary(Guid userId, CancellationToken cancellationToken)
    {
        var summary = await _reputationService.GetSummaryAsync(userId, cancellationToken);
        return Ok(summary);
    }

    [HttpGet("leaderboard")]
    [AllowAnonymous]
    public async Task<IActionResult> GetLeaderboard([FromQuery] int top = 10, CancellationToken cancellationToken = default)
    {
        var leaderboard = await _reputationService.GetLeaderboardAsync(top, cancellationToken);
        return Ok(leaderboard);
    }
}
