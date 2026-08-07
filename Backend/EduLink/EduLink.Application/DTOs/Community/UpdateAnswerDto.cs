namespace EduLink.Application.DTOs.Community;

public sealed record UpdateAnswerDto
{
    public string Content { get; init; } = string.Empty;
}