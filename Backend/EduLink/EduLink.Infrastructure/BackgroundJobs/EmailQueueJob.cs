using System;
using System.Threading;
using System.Threading.Tasks;
using EduLink.Application.Interfaces.External;
using EduLink.Infrastructure.Settings;
using Hangfire;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;

namespace EduLink.Infrastructure.BackgroundJobs
{
    public class EmailQueueJob : IEmailQueue
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailQueueJob> _logger;
        private readonly IBackgroundJobClient _backgroundJobClient;

        public EmailQueueJob(IOptions<EmailSettings> emailSettings, ILogger<EmailQueueJob> logger, IBackgroundJobClient backgroundJobClient)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
            _backgroundJobClient = backgroundJobClient;
        }

        public void QueueEmail(string to, string subject, string body, bool isHtml = true)
        {
            _backgroundJobClient.Enqueue(() => SendEmailWithSmtpAsync(to, subject, body, isHtml, CancellationToken.None));
            _logger.LogInformation("Email to {To} enqueued successfully via Hangfire", to);
        }

        [AutomaticRetry(Attempts = 3)]
        public async Task SendEmailWithSmtpAsync(string to, string subject, string body, bool isHtml, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_emailSettings.Host) || string.IsNullOrWhiteSpace(_emailSettings.Email))
            {
                _logger.LogWarning("SMTP Settings not configured properly. Mocking email send to {To}.", to);
                _logger.LogInformation("Mock Email Body: {Body}", body);
                return;
            }

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("EduLink", _emailSettings.Email));
                message.To.Add(MailboxAddress.Parse(to));
                message.Subject = subject;
                message.Body = new TextPart(isHtml ? TextFormat.Html : TextFormat.Plain)
                {
                    Text = body
                };

                using var client = new SmtpClient();
                
                // Connect to SMTP Server
                await client.ConnectAsync(
                    _emailSettings.Host, 
                    _emailSettings.Port, 
                    MailKit.Security.SecureSocketOptions.StartTls, 
                    cancellationToken);

                // Authenticate
                await client.AuthenticateAsync(_emailSettings.Email, _emailSettings.Password, cancellationToken);

                // Send Message
                await client.SendAsync(message, cancellationToken);

                // Disconnect
                await client.DisconnectAsync(true, cancellationToken);

                _logger.LogInformation("Email to {To} sent successfully via SMTP.", to);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {To} via SMTP. Retrying locally by logging.", to);
                _logger.LogInformation("[LOGGED EMAIL BACKUP] To: {To}, Subject: {Subject}, Body: {Body}", to, subject, body);
                throw; // Rethrow to allow Hangfire to retry
            }
        }
    }
}
