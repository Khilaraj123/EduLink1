using EduLink.Domain.Certificates.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface ICertificateRepository : IBaseRepository<Certificate>
    {
        Task<IReadOnlyCollection<Certificate>> GetByUserIdAsync(Guid userId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Certificate>> GetByVerificationCodeAsync(string verificationCode,
            CancellationToken cancellationToken = default);
    }
}
