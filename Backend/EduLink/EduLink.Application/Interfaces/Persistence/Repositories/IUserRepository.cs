using EduLink.Domain.Identity.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<User?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task<User?> GetByUserNameAsync(
            string userName,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task<(IReadOnlyCollection<User> Items, int TotalCount)> GetPagedAsync(
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task<(IReadOnlyCollection<User> Items, int TotalCount)> SearchPagedAsync(
            string query,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}