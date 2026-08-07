using EduLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Admin;

[Route("api/admin/audit-logs")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AuditLogsController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly ILogger<AuditLogsController> _logger;

    public AuditLogsController(IAdminService adminService, ILogger<AuditLogsController> logger)
    {
        _adminService = adminService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? action = null,
        [FromQuery] string? entityType = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _adminService.GetAuditLogsAsync(page, pageSize, action, entityType, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get audit logs");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var log = await _adminService.GetAuditLogByIdAsync(id, cancellationToken);
            if (log is null) return NotFound(new { message = "Audit log not found." });
            return Ok(log);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get audit log {LogId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }
}
