using EduLink.Domain.Learning.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        Task<Category?> GetByNameAsync(
            string name,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Category>> GetActiveAsync(
            CancellationToken cancellationToken = default);
    }
}
