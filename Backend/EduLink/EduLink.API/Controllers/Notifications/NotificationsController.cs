using EduLink.Application.Interfaces.Services.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Notifications
{
    [Authorize(Roles = "Admin")]
    [Route("api/notifications")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationsController> _logger;

        public NotificationsController(
            INotificationService notificationService,
            ILogger<NotificationsController> logger)
        {
            _notificationService = notificationService;
            _logger = logger;
        }

        [HttpPost("email")]
        public async Task<IActionResult> SendEmail(
            [FromQuery] string email,
            [FromQuery] string subject,
            [FromBody] string message,
            CancellationToken cancellationToken)
        {
            await _notificationService.SendEmailNotificationAsync(
                email,
                subject,
                message,
                cancellationToken);

            return Ok(new
            {
                Message = "Email notification sent."
            });
        }

        [HttpPost("push")]
        public async Task<IActionResult> SendPush(
            Guid userId,
            [FromQuery] string title,
            [FromBody] string message,
            CancellationToken cancellationToken)
        {
            await _notificationService.SendPushNotificationAsync(
                userId,
                title,
                message,
                cancellationToken);

            return Ok(new
            {
                Message = "Push notification sent."
            });
        }

        [HttpPost("in-app")]
        public async Task<IActionResult> SendInApp(
            Guid userId,
            [FromQuery] string title,
            [FromBody] string message,
            CancellationToken cancellationToken)
        {
            await _notificationService.SendInAppNotificationAsync(
                userId,
                title,
                message,
                cancellationToken);

            return Ok(new
            {
                Message = "In-app notification sent."
            });
        }
    }
}