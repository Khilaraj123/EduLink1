using EduLink.Application.DTOs.Certificate;

namespace EduLink.Application.Interfaces.Services;

public interface ICertificateService
{
    Task<CertificateDto> GetByIdAsync(
        Guid certificateId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<CertificateDto>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<CertificateDto> GetByVerificationCodeAsync(
        string verificationCode,
        CancellationToken cancellationToken = default);

    Task<CertificateDto> IssueAsync(
        Guid userId,
        Guid courseId,
        CancellationToken cancellationToken = default);
}