using EduLink.Domain.Profiles.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface IUserProfileRepository : IBaseRepository<UserProfile>
    {
        Task<IReadOnlyCollection<UserProfile>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
