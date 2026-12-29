namespace EduLink.Application.DTOs.Community
{
    public sealed record AnswerDto
    {
        public Guid Id { get; init; }
        public Guid QuestionId { get; init; }
        public Guid AuthorId { get; init; }
        public string Body { get; init; } = string.Empty;
        public int UpvoteCount { get; init; }
        public int DownvoteCount { get; init; }
        public bool IsAccepted { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
