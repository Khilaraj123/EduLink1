using EduLink.Domain.Common;
using EduLink.Domain.Learning.Events;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Domain.Learning.Aggregates;

public class Lesson : AuditableEntity
{
    private Lesson()
    {
        // EF Core
    }

    internal Lesson(
        Guid sectionId,
        string title,
        LessonType type,
        int orderIndex,
        int durationInSeconds,
        bool isFree = false,
        string? content = null,
        string? videoUrl = null)
    {
        if (sectionId == Guid.Empty)
            throw new DomainException("Section is required.");

        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Lesson title is required.");

        if (orderIndex < 0)
            throw new DomainException("Order index cannot be negative.");

        if (durationInSeconds < 0)
            throw new DomainException("Duration cannot be negative.");

        if (type == LessonType.Video && string.IsNullOrWhiteSpace(videoUrl))
            throw new DomainException("Video URL is required for video lessons.");

        if (type == LessonType.Text && string.IsNullOrWhiteSpace(content))
            throw new DomainException("Content is required for text lessons.");

        SectionId = sectionId;
        Title = title;
        Type = type;
        OrderIndex = orderIndex;
        DurationInSeconds = durationInSeconds;
        IsFree = isFree;
        Content = content;
        VideoUrl = videoUrl;
    }

    public Guid SectionId { get; private set; }
    public string Title { get; private set; } = default!;
    public LessonType Type { get; private set; }
    public string? Content { get; private set; }
    public string? VideoUrl { get; private set; }
    public int DurationInSeconds { get; private set; }
    public bool IsFree { get; private set; }
    public int OrderIndex { get; private set; }

    public void UpdateContent(string? content, string? videoUrl)
    {
        if (Type == LessonType.Video && string.IsNullOrWhiteSpace(videoUrl))
            throw new DomainException("Video URL is required for video lessons.");

        if (Type == LessonType.Text && string.IsNullOrWhiteSpace(content))
            throw new DomainException("Content is required for text lessons.");

        Content = content;
        VideoUrl = videoUrl;
    }

    public void UpdateDetails(string title, int durationInSeconds, bool isFree)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Lesson title is required.");

        if (durationInSeconds < 0)
            throw new DomainException("Duration cannot be negative.");

        Title = title;
        DurationInSeconds = durationInSeconds;
        IsFree = isFree;
    }

    public void Reorder(int orderIndex)
    {
        if (orderIndex < 0)
            throw new DomainException("Order index cannot be negative.");

        OrderIndex = orderIndex;
    }

    public void Complete(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new DomainException("User is required.");

        AddDomainEvent(new LessonCompletedEvent(Id, SectionId, userId));
    }
}