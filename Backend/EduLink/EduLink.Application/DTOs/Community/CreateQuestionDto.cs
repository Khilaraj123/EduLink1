namespace EduLink.Application.DTOs.Community;

public sealed record CreateQuestionDto
{
    public Guid UserId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public Guid? ScopeId { get; init; } = null;
    public string Scope { get; init; } = "Global";
    public IReadOnlyCollection<string> Tags { get; init; } = new List<string>();
    public IReadOnlyCollection<Guid>? AttachmentIds { get; init; }
}