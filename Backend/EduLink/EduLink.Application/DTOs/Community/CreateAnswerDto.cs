namespace EduLink.Application.DTOs.Community;

public sealed record CreateAnswerDto
{
    public Guid QuestionId { get; init; }
    public Guid UserId { get; init; }
    public string Content { get; init; } = string.Empty;
}