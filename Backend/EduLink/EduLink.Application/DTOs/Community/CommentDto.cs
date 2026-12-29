using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.DTOs.Community;

public sealed record CommentDto
{
    public Guid Id { get; init; }
    public Guid AuthorId { get; init; }
    public VoteTargetType TargetType { get; init; }
    public Guid TargetId { get; init; }
    public string Body { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
