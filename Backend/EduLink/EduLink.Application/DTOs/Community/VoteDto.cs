namespace EduLink.Application.DTOs.Community
{
    public sealed record VoteDto
    {
        public Guid UserId { get; init; }
        public Guid TargetId { get; init; }
        public string TargetType { get; init; } = string.Empty;
        public bool IsUpvote { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
