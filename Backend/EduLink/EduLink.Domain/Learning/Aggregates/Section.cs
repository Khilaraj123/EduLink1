using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Domain.Learning.Aggregates;

public class Section : AuditableEntity
{
    private readonly List<Lesson> _lessons = new();

    private Section()
    {
        // EF Core
    }

    internal Section(Guid courseId, string title, int orderIndex)
    {
        if (courseId == Guid.Empty)
            throw new DomainException("Course is required.");

        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Section title is required.");

        if (orderIndex < 0)
            throw new DomainException("Order index cannot be negative.");

        CourseId = courseId;
        Title = title;
        OrderIndex = orderIndex;
    }

    public Guid CourseId { get; private set; }
    public string Title { get; private set; } = default!;
    public int OrderIndex { get; private set; }

    public IReadOnlyCollection<Lesson> Lessons => _lessons.AsReadOnly();

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Section title is required.");

        Title = title;
    }

    

    public void Reorder(int orderIndex)
    {
        if (orderIndex < 0)
            throw new DomainException("Order index cannot be negative.");

        OrderIndex = orderIndex;
    }

    public Lesson AddLesson(
        string title,
        LessonType type,
        int orderIndex,
        int durationInSeconds,
        bool isFree = false,
        string? content = null,
        string? videoUrl = null)
    {
        if (_lessons.Any(l => l.OrderIndex == orderIndex))
            throw new DomainException($"A lesson with order index {orderIndex} already exists.");

        var lesson = new Lesson(Id, title, type, orderIndex, durationInSeconds, isFree, content, videoUrl);
        _lessons.Add(lesson);
        return lesson;
    }

    public void RemoveLesson(Guid lessonId)
    {
        var lesson = _lessons.FirstOrDefault(l => l.Id == lessonId)
            ?? throw new DomainException("Lesson not found.");

        _lessons.Remove(lesson);
    }
}