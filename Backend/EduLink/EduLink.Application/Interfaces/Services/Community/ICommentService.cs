using EduLink.Application.DTOs.Community;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.Interfaces.Services.Community;

public interface ICommentService
{
    Task<IReadOnlyCollection<CommentDto>> GetByTargetAsync(
        VoteTargetType targetType,
        Guid targetId,
        CancellationToken cancellationToken = default);

    Task<CommentDto> CreateAsync(
        CreateCommentDto request,
        CancellationToken cancellationToken = default);

    Task<CommentDto> UpdateAsync(
        Guid commentId,
        UpdateCommentDto request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid commentId,
        CancellationToken cancellationToken = default);
}
