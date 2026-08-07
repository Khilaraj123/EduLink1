using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Notifications;
using EduLink.Domain.Notifications.Aggregates;
using EduLink.Domain.SharedKernel.Enums;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace EduLink.Infrastructure.Services.Notifications
{
    public sealed class NotificationService : INotificationService
    {
        private readonly IEmailNotificationService _emailService;
        private readonly ISignalRNotifier _signalRNotifier;
        private readonly INotificationRepository _notificationRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            IEmailNotificationService emailService,
            ISignalRNotifier signalRNotifier,
            INotificationRepository notificationRepository,
            IUnitOfWork unitOfWork,
            ILogger<NotificationService> logger)
        {
            _emailService = emailService;
            _signalRNotifier = signalRNotifier;
            _notificationRepository = notificationRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task SendEmailNotificationAsync(
            string email,
            string subject,
            string message,
            CancellationToken cancellationToken = default)
        {
            await _emailService.SendAsync(email, subject, message, cancellationToken);
            _logger.LogInformation(
                "EMAIL sent => To: {Email}, Subject: {Subject}",
                email,
                subject);
        }

        public async Task SendPushNotificationAsync(
            Guid userId,
            string title,
            string message,
            CancellationToken cancellationToken = default)
        {
            await _signalRNotifier.NotifyUserAsync(userId, "ReceivePushNotification", new { Title = title, Message = message }, cancellationToken);
            _logger.LogInformation(
                "PUSH sent => User: {UserId}, Title: {Title}",
                userId,
                title);
        }

        public async Task SendInAppNotificationAsync(
            Guid userId,
            string title,
            string message,
            CancellationToken cancellationToken = default)
        {
            var notification = new Notification(userId, NotificationType.System, message);
            
            await _notificationRepository.AddAsync(notification, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _signalRNotifier.NotifyUserAsync(userId, "ReceiveNotification", notification, cancellationToken);

            _logger.LogInformation(
                "IN-APP sent => User: {UserId}, Title: {Title}",
                userId,
                title);
        }
    }
}