using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using EduLink.Application.Interfaces.External;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services;
using Hangfire;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.BackgroundJobs
{
    public class CertificateGeneratorJob : ICertificateGeneratorQueue
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<CertificateGeneratorJob> _logger;
        private readonly IBackgroundJobClient _backgroundJobClient;

        public CertificateGeneratorJob(IServiceScopeFactory scopeFactory, ILogger<CertificateGeneratorJob> logger, IBackgroundJobClient backgroundJobClient)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _backgroundJobClient = backgroundJobClient;
        }

        public void QueueCertificateGeneration(Guid userId, Guid courseId)
        {
            _backgroundJobClient.Enqueue(() => GenerateCertificateAsync(userId, courseId, CancellationToken.None));
            _logger.LogInformation("Certificate generation for user {UserId} and course {CourseId} enqueued successfully via Hangfire", userId, courseId);
        }

        [AutomaticRetry(Attempts = 3)]
        public async Task GenerateCertificateAsync(Guid userId, Guid courseId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting certificate generation for user {UserId} and course {CourseId}", userId, courseId);

            using (var scope = _scopeFactory.CreateScope())
            {
                var certificateService = scope.ServiceProvider.GetRequiredService<ICertificateService>();
                var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
                var emailQueue = scope.ServiceProvider.GetRequiredService<IEmailQueue>();

                // Generate the certificate
                var certificateDto = await certificateService.IssueAsync(userId, courseId, cancellationToken);

                _logger.LogInformation("Certificate {CertificateId} successfully generated for user {UserId} and course {CourseId}", certificateDto.Id, userId, courseId);

                // Fetch the student's email to send the confirmation notification
                var student = await userRepository.GetByIdAsync(userId, cancellationToken);
                if (student != null && !string.IsNullOrWhiteSpace(student.Email))
                {
                    var safeUserName = WebUtility.HtmlEncode(certificateDto.UserName);
                    var safeCourseName = WebUtility.HtmlEncode(certificateDto.CourseName);
                    var safeVerificationCode = WebUtility.HtmlEncode(certificateDto.VerificationCode);
                    var safePdfUrl = WebUtility.HtmlEncode(certificateDto.PdfUrl);

                    var emailSubject = $"Congratulations on completing {certificateDto.CourseName}!";
                    var emailBody = $@"
                        <h2>Congratulations, {safeUserName}!</h2>
                        <p>You have successfully completed the course <strong>{safeCourseName}</strong>.</p>
                        <p>Your certificate of completion has been generated and is ready to download.</p>
                        <ul>
                            <li><strong>Verification Code:</strong> {safeVerificationCode}</li>
                            <li><strong>Issued Date:</strong> {certificateDto.IssuedAt:MMMM dd, yyyy}</li>
                        </ul>
                        <p>You can verify or view your certificate online using verification code, or access the PDF directly: <a href='{safePdfUrl}'>Download Certificate PDF</a>.</p>
                        <br/>
                        <p>Best regards,<br/>EduLink Team</p>";

                    emailQueue.QueueEmail(student.Email, emailSubject, emailBody, isHtml: true);
                    _logger.LogInformation("Certificate ready notification email enqueued for {Email}", student.Email);
                }
            }
        }
    }
}
