using EduLink.Application.DTOs.Certificate;

namespace EduLink.Application.Interfaces.External
{
    public interface IPdfCertificateService
    {
        Task<string> GenerateAndSaveCertificateAsync(
        CertificateGenerationData certificateData,
        CancellationToken cancellationToken = default);

        byte[] GenerateCertificatePdf(CertificateGenerationData certificateData);
    }
}
