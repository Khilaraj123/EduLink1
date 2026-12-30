namespace EduLink.Application.DTOs.Classroom;

public sealed record ClassroomAnnouncementDto
{
    public Guid Id { get; init; }
    public Guid ClassroomId { get; init; }
    public Guid AuthorId { get; init; }
    public string AuthorName { get; init; } = string.Empty;
    public string AuthorRole { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public bool IsScheduled { get; init; }
    public DateTime? ScheduledFor { get; init; }
    public DateTime CreatedAt { get; init; }
    public IReadOnlyCollection<string> Attachments { get; init; } = Array.Empty<string>();
}

public sealed record CreateClassroomAnnouncementDto
{
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public bool IsScheduled { get; init; }
    public DateTime? ScheduledFor { get; init; }
}
