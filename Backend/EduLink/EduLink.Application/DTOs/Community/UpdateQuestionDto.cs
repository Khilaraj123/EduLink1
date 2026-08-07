namespace EduLink.Application.DTOs.Community;

public sealed record UpdateQuestionDto
{
    public string Title { get; init; } = string.Empty;
    public string Body { get; init; } = string.Empty;
    public string Tags {  get; init; } = string.Empty;
}