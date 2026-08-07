using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EduLink.Application.Interfaces.External;
using EduLink.Application.Interfaces.Services.Notifications;

namespace EduLink.Infrastructure.Services.Notifications
{
    public sealed class EmailNotificationService : IEmailNotificationService
    {
        private readonly IEmailQueue _emailQueue;

        public EmailNotificationService(IEmailQueue emailQueue)
        {
            _emailQueue = emailQueue;
        }

        public Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default)
        {
            _emailQueue.QueueEmail(to, subject, htmlBody, isHtml: true);
            return Task.CompletedTask;
        }

        public Task SendBulkAsync(IReadOnlyCollection<string> recipients, string subject, string htmlBody, CancellationToken cancellationToken = default)
        {
            foreach (var recipient in recipients)
            {
                _emailQueue.QueueEmail(recipient, subject, htmlBody, isHtml: true);
            }
            return Task.CompletedTask;
        }

        public Task SendTemplateAsync(string to, string templateName, object model, CancellationToken cancellationToken = default)
        {
            // Simple fallback template rendering
            string subject = $"EduLink Notification: {templateName}";
            string body = $"<h3>EduLink Notification</h3><p>Template: {templateName}</p>";
            
            if (model != null)
            {
                body += "<p>Details:</p><ul>";
                foreach (var prop in model.GetType().GetProperties())
                {
                    body += $"<li><strong>{prop.Name}:</strong> {prop.GetValue(model)}</li>";
                }
                body += "</ul>";
            }

            _emailQueue.QueueEmail(to, subject, body, isHtml: true);
            return Task.CompletedTask;
        }
    }
}
