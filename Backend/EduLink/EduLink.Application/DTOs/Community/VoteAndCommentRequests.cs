using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.DTOs.Community;

public sealed record CreateCommentDto
{
    public VoteTargetType TargetType { get; init; }
    public Guid TargetId { get; init; }
    public string Body { get; init; } = string.Empty;
}

public sealed record UpdateCommentDto
{
    public string Body { get; init; } = string.Empty;
}

public sealed record VoteRequestDto
{
    /// <summary>1 for upvote, -1 for downvote</summary>
    public int Value { get; init; }
}

public sealed record VoteResultDto
{
    public Guid TargetId { get; init; }
    public int UpVoteCount { get; init; }
    public int DownVoteCount { get; init; }
    /// <summary>Current user's vote: 1, -1, or null if removed/none</summary>
    public int? UserVote { get; init; }
}
