using EduLink.Domain.Common;

namespace EduLink.Domain.Classrooms.Aggregates;

public class ClassroomAnnouncement : BaseEntity
{
    private ClassroomAnnouncement()
    {
        // EF Core
    }

    public ClassroomAnnouncement(
        Guid classroomId,
        Guid authorId,
        string title,
        string content,
        bool isScheduled = false,
        DateTime? scheduledFor = null)
    {
        if (classroomId == Guid.Empty)
            throw new DomainException("Classroom is required.");

        if (authorId == Guid.Empty)
            throw new DomainException("Author is required.");

        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Announcement title is required.");

        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Announcement content is required.");

        ClassroomId = classroomId;
        AuthorId = authorId;
        Title = title.Trim();
        Content = content.Trim();
        IsScheduled = isScheduled;
        ScheduledFor = scheduledFor;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid ClassroomId { get; private set; }
    public Guid AuthorId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;
    public bool IsScheduled { get; private set; }
    public DateTime? ScheduledFor { get; private set; }
    public DateTime CreatedAt { get; private set; }
}
