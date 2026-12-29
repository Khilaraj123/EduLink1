using EduLink.Application.DTOs.Community;

namespace EduLink.Application.Interfaces.Services.Community
{
    public interface IQuestionService
    {
        Task<IReadOnlyCollection<QuestionDto>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<QuestionDto> GetByIdAsync(
            Guid questionId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<QuestionDto>> GetTrendingAsync(
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<QuestionDto>> SearchAsync(
            string keyword,
            CancellationToken cancellationToken = default);

        Task<QuestionDto> CreateAsync(
            CreateQuestionDto request,
            CancellationToken cancellationToken = default);

        Task<QuestionDto> UpdateAsync(
            Guid questionId,
            UpdateQuestionDto request,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            Guid questionId,
            CancellationToken cancellationToken = default);

        Task UpVoteAsync(
            Guid questionId,
            CancellationToken cancellationToken = default);

        Task DownVoteAsync(
            Guid questionId,
            CancellationToken cancellationToken = default);

        Task<VoteResultDto> VoteAsync(
            Guid questionId,
            int value,
            CancellationToken cancellationToken = default);

        Task<int?> GetUserVoteAsync(
            Guid questionId,
            CancellationToken cancellationToken = default);
    }
}
