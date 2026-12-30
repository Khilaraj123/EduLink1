using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.Notifications;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.SharedKernel.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.API.Controllers.Notifications
{
    [Authorize]
    [Route("api/notifications")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly IApplicationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<NotificationsController> _logger;

        public NotificationsController(
            INotificationService notificationService,
            IApplicationDbContext dbContext,
            ICurrentUserService currentUserService,
            ILogger<NotificationsController> logger)
        {
            _notificationService = notificationService;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        private static (string Title, string UiType) MapNotificationMeta(NotificationType type) => type switch
        {
            NotificationType.Enrollment => ("Course Enrollment", "success"),
            NotificationType.Assignment => ("Assignment", "info"),
            NotificationType.GradePosted => ("Grade Posted", "success"),
            NotificationType.Message => ("New Follower", "info"),
            NotificationType.Announcement => ("Announcement", "info"),
            NotificationType.LiveSession => ("Live Session", "warning"),
            _ => ("Notification", "info")
        };

        [HttpGet("me")]
        public async Task<IActionResult> GetMyNotifications(CancellationToken cancellationToken)
        {
            var userId = _currentUserService.GetUserId();
            var rows = await _dbContext.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(100)
                .ToListAsync(cancellationToken);

            var result = rows.Select(n =>
            {
                var (title, uiType) = MapNotificationMeta(n.Type);
                if (n.RelatedEntityType == "User")
                    title = "New Follower";

                return new
                {
                    id = n.Id,
                    title,
                    message = n.Message,
                    type = uiType,
                    channel = "in-app",
                    isRead = n.IsRead,
                    relatedEntityId = n.RelatedEntityId,
                    relatedEntityType = n.RelatedEntityType,
                    createdAt = DateTime.SpecifyKind(n.CreatedAt, DateTimeKind.Utc)
                };
            });

            return Ok(result);
        }

        [HttpPut("{id:guid}/read")]
        public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.GetUserId();
            var notification = await _dbContext.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId, cancellationToken);

            if (notification is null)
                return NotFound(new { message = "Notification not found." });

            if (!notification.IsRead)
            {
                notification.MarkAsRead();
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            return NoContent();
        }

        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
        {
            var userId = _currentUserService.GetUserId();
            var unread = await _dbContext.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync(cancellationToken);

            foreach (var n in unread)
                n.MarkAsRead();

            if (unread.Count > 0)
                await _dbContext.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearMyNotifications(CancellationToken cancellationToken)
        {
            var userId = _currentUserService.GetUserId();
            var all = await _dbContext.Notifications
                .Where(n => n.UserId == userId)
                .ToListAsync(cancellationToken);

            if (all.Count > 0)
            {
                _dbContext.Notifications.RemoveRange(all);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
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

        [Authorize(Roles = "Admin")]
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

        [Authorize(Roles = "Admin")]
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