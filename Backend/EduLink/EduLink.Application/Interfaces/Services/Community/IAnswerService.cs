using EduLink.Application.DTOs.Community;

namespace EduLink.Application.Interfaces.Services.Community
{
    public interface IAnswerService
    {
        Task<AnswerDto> GetByIdAsync(
        Guid answerId,
        CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<AnswerDto>> GetByQuestionIdAsync(
            Guid questionId,
            CancellationToken cancellationToken = default);

        Task<AnswerDto> PostAsync(
            CreateAnswerDto request,
            CancellationToken cancellationToken = default);

        Task<AnswerDto> UpdateAsync(
            Guid answerId,
            UpdateAnswerDto request,
            CancellationToken cancellationToken = default);

        Task AcceptAsync(
            Guid answerId,
            CancellationToken cancellationToken = default);

        Task UpVoteAsync(
            Guid answerId,
            CancellationToken cancellationToken = default);

        Task<VoteResultDto> VoteAsync(
            Guid answerId,
            int value,
            CancellationToken cancellationToken = default);

        Task<int?> GetUserVoteAsync(
            Guid answerId,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            Guid answerId,
            CancellationToken cancellationToken = default);
    }
}
