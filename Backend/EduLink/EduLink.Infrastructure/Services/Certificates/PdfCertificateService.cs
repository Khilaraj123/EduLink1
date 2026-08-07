using EduLink.Application.DTOs.Certificate;
using EduLink.Application.Interfaces.External;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Data.Common;

namespace EduLink.Infrastructure.Services.Certificates
{
    public class PdfCertificateService : IPdfCertificateService
    {
        private readonly string _certificatesPath;
        private readonly ILogger<PdfCertificateService> _logger;

        public PdfCertificateService(ILogger<PdfCertificateService> logger)
        {
            _logger = logger;

            _certificatesPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "certificates");

            if (!Directory.Exists(_certificatesPath))
            {
                Directory.CreateDirectory(_certificatesPath);
                _logger.LogInformation(
                    "Created certificates directory at {Path}",
                    _certificatesPath);
            }

            QuestPDF.Settings.License = LicenseType.Community;
        }


        public async Task<string> GenerateAndSaveCertificateAsync(CertificateGenerationData certificateData, CancellationToken cancellationToken = default)
        {
            try
            {
                var pdfBytes = GenerateCertificatePdf(certificateData);

                var certificateFolderPath = Path.Combine(
                _certificatesPath,
                certificateData.CertificateId.ToString());

                if (!Directory.Exists(certificateFolderPath))
                    Directory.CreateDirectory(certificateFolderPath);

                var fileName = $"certificate-{certificateData.VerificationCode}.pdf";
                var filePath = Path.Combine(certificateFolderPath, fileName);

                await File.WriteAllBytesAsync(filePath, pdfBytes, cancellationToken);

                _logger.LogInformation(
                    "Certificate PDF saved locally at {FilePath}",
                    filePath);

                var relativeUrl = $"/certificates/{certificateData.CertificateId}/{fileName}";

                return relativeUrl;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Failed to generate and save certificate PDF");
                throw;
            }
        }

        public byte[] GenerateCertificatePdf(CertificateGenerationData certificateData)
        {
            try
            {
                return Document
                    .Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Size(PageSizes.A4.Landscape());
                            page.Margin(40);

                            page.Content().Column(column =>
                            {
                                column.Item().Height(20).Background("#D4AF37");

                                column.Item().PaddingVertical(30).Row(row =>
                                {
                                    row.RelativeItem().Text("CERTIFICATE OF COMPLETION")
                                        .FontSize(48)
                                        .Bold()
                                        .AlignCenter()
                                        .FontColor("#1F3A70");
                                });
                                column.Item().PaddingVertical(20).Text("")
                                .AlignCenter();

                                column.Item().PaddingVertical(10).Row(row =>
                                {
                                    row.RelativeItem().Text("This certifies that")
                                        .FontSize(14)
                                        .AlignCenter()
                                        .FontColor("#333333");
                                });

                                column.Item().PaddingVertical(15).Row(row =>
                                {
                                    row.RelativeItem().Text(certificateData.StudentName)
                                        .FontSize(32)
                                        .Bold()
                                        .AlignCenter()
                                        .FontColor("#1F3A70");
                                });

                                column.Item().PaddingVertical(10).Row(row =>
                                {
                                    row.RelativeItem().Text("has successfully completed the course")
                                        .FontSize(14)
                                        .AlignCenter()
                                        .FontColor("#333333");
                                });

                                column.Item().PaddingVertical(15).Row(row =>
                                {
                                    row.RelativeItem().Text(certificateData.CourseName)
                                        .FontSize(24)
                                        .Bold()
                                        .AlignCenter()
                                        .FontColor("#D4AF37");
                                });

                                column.Item().PaddingVertical(20).Text("")
                                .AlignCenter();

                                column.Item().PaddingVertical(10).Row(row =>
                                {
                                    row.RelativeItem().Column(innerColumn =>
                                    {
                                        innerColumn.Item().Text($"Issued: {certificateData.IssuedDate:MMMM dd, yyyy}")
                                            .FontSize(11)
                                            .AlignCenter()
                                            .FontColor("#666666");

                                        innerColumn.Item().PaddingTop(5)
                                            .Text($"Verification Code: {certificateData.VerificationCode}")
                                            .FontSize(10)
                                            .AlignCenter()
                                            .FontColor("#666666");
                                    });
                                });
                                column.Item().PaddingVertical(30).Row(row =>
                                {
                                    // Instructor signature
                                    row.RelativeItem().Column(innerColumn =>
                                    {
                                        innerColumn.Item().Height(60).Text("").AlignCenter();
                                        innerColumn.Item().BorderTop(1).PaddingTop(5)
                                            .Text(certificateData.InstructorName)
                                            .FontSize(11)
                                            .AlignCenter()
                                            .Bold();
                                        innerColumn.Item().Text("Instructor")
                                            .FontSize(10)
                                            .AlignCenter()
                                            .FontColor("#666666");
                                    });
                                    row.RelativeItem().Column(innerColumn =>
                                    {
                                        innerColumn.Item().Height(60).Text("EduLink")
                                            .FontSize(14)
                                            .Bold()
                                            .AlignCenter()
                                            .FontColor("#1F3A70");
                                    });
                                });

                                // Footer
                                column.Item().PaddingTop(20).BorderTop(1)
                                    .PaddingTop(10)
                                    .Text("This certificate is issued by EduLink and verifies course completion.")
                                    .FontSize(9)
                                    .AlignCenter()
                                    .FontColor("#999999");
                            });
                        });
                    }).GeneratePdf();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate certificate PDF");
                throw;
            }
        }
    }
}
