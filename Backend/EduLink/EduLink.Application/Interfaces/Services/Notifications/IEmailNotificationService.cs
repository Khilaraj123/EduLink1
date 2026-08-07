namespace EduLink.Application.Interfaces.Services.Notifications
{
    public interface IEmailNotificationService
    {
        Task SendAsync(
            string to,
            string subject,
            string htmlBody,
            CancellationToken cancellationToken = default);

        Task SendBulkAsync(
            IReadOnlyCollection<string> recipients,
            string subject,
            string htmlBody,
            CancellationToken cancellationToken = default);

        Task SendTemplateAsync(
            string to,
            string templateName,
            object model,
            CancellationToken cancellationToken = default);
    }
}
