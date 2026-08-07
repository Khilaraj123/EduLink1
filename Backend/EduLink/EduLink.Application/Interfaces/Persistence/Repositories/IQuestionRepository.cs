using EduLink.Domain.Community.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface IQuestionRepository : IBaseRepository<Question>
    {
        Task<IReadOnlyCollection<Question>> SearchAsync(
            string keyword,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Question>> GetTrendingQuestionsAsync(
            CancellationToken cancellationToken = default);

        Task <IReadOnlyCollection<Question>> GetByAuthorIdAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}