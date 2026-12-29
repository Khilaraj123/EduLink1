using EduLink.Domain.Common;

namespace EduLink.Domain.Classrooms.Aggregates;

public class ClassroomNote : SoftDeleteEntity
{
    private ClassroomNote() { }

    public ClassroomNote(
        Guid classroomId,
        Guid authorId,
        string title,
        string content,
        string? fileUrl = null)
    {
        if (classroomId == Guid.Empty)
            throw new DomainException("Classroom is required.");

        if (authorId == Guid.Empty)
            throw new DomainException("Author is required.");

        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Note title is required.");

        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Note content is required.");

        ClassroomId = classroomId;
        AuthorId = authorId;
        Title = title.Trim();
        Content = content.Trim();
        FileUrl = string.IsNullOrWhiteSpace(fileUrl) ? null : fileUrl.Trim();
    }

    public Guid ClassroomId { get; private set; }
    public Guid AuthorId { get; private set; }
    public string Title { get; private set; } = default!;
    public string Content { get; private set; } = default!;
    public string? FileUrl { get; private set; }

    public void Update(string title, string content, string? fileUrl = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Note title is required.");

        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Note content is required.");

        Title = title.Trim();
        Content = content.Trim();
        FileUrl = string.IsNullOrWhiteSpace(fileUrl) ? null : fileUrl.Trim();
        MarkUpdated();
    }
}
