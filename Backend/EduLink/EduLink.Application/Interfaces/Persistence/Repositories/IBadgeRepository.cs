using EduLink.Domain.Certificates.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface IBadgeRepository : IBaseRepository<Badge>
    {
        Task<IReadOnlyCollection<Badge>> GetByUserIdAsync(Guid userId,
            CancellationToken cancellationToken = default);
    }
}
