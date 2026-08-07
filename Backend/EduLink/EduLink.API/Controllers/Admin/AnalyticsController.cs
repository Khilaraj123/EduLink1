using EduLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Admin;

[Route("api/admin/analytics")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AnalyticsController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly ILogger<AnalyticsController> _logger;

    public AnalyticsController(IAdminService adminService, ILogger<AnalyticsController> logger)
    {
        _adminService = adminService;
        _logger = logger;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken = default)
    {
        try
        {
            var dashboard = await _adminService.GetDashboardAsync(cancellationToken);
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get admin dashboard");
            return BadRequest(new { message = ex.Message });
        }
    }
}
