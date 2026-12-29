using EduLink.Domain.Common;
using EduLink.Domain.Learning.Events;
using EduLink.Domain.SharedKernel.Enums;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.Domain.Learning.Aggregates;

public class Course : SoftDeleteEntity
{
    private readonly List<Section> _sections = new();
    private readonly List<Review> _reviews = new();

    private Course() {}

    public Course(
        string title,
        string slug,
        string description,
        Guid instructorId,
        Money price,
        CourseLevel level,
        bool isPublished,
        string language = "en",
        string? thumbnailUrl = null
        )
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Course title is required.");

        if (string.IsNullOrWhiteSpace(slug))
            throw new DomainException("Course slug is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Course description is required.");

        if (instructorId == Guid.Empty)
            throw new DomainException("Instructor is required.");

        if (price is null)
            throw new DomainException("Price is required.");

        if (string.IsNullOrWhiteSpace(language))
            throw new DomainException("Language is required.");

        Title = title;
        Slug = slug.ToLowerInvariant();
        Description = description;
        InstructorId = instructorId;
        Price = price;
        Level = level;
        Language = language;
        ThumbnailUrl = thumbnailUrl;
        Status = isPublished ? CourseStatus.Published : CourseStatus.Draft;
        IsPublished = isPublished;

        AddDomainEvent(new CourseCreatedEvent(Id, InstructorId, Title));
    }

    public string Title { get; private set; } = default!;
    public string Slug { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public string? ThumbnailUrl { get; private set; }
    public Money Price { get; private set; } = default!;
    public CourseLevel Level { get; private set; }
    public string Language { get; private set; } = "en";
    public CourseStatus Status { get; private set; }
    public Guid InstructorId { get; private set; }
    public bool IsPublished { get; private set; }

    public IReadOnlyCollection<Section> Sections => _sections.AsReadOnly();
    public IReadOnlyCollection<Review> Reviews => _reviews.AsReadOnly();

    public void UpdateDetails(
        string title,
        string description,
        CourseLevel level,
        string language,
        string? thumbnailUrl = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Course title is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Course description is required.");

        if (string.IsNullOrWhiteSpace(language))
            throw new DomainException("Language is required.");

        if (Status == CourseStatus.Archived)
            throw new DomainException("Cannot update an archived course.");

        Title = title;
        Description = description;
        Level = level;
        Language = language;
        ThumbnailUrl = thumbnailUrl;
    }

    public void UpdatePrice(Money price)
    {
        if (price is null)
            throw new DomainException("Price is required.");

        if (Status == CourseStatus.Archived)
            throw new DomainException("Cannot update price of an archived course.");

        Price = price;
    }

    public void Publish()
    {
        if (Status == CourseStatus.Published)
            throw new DomainException("Course is already published.");

        if (Status == CourseStatus.Archived)
            throw new DomainException("Cannot publish an archived course.");

        if (!_sections.Any())
            throw new DomainException("Course must have at least one section before publishing.");

        if (_sections.All(s => !s.Lessons.Any()))
            throw new DomainException("Course must have at least one lesson before publishing.");

        Status = CourseStatus.Published;
        IsPublished = true;

        AddDomainEvent(new CoursePublishedEvent(Id, InstructorId, Title));
    }

    public void Archive()
    {
        if (Status == CourseStatus.Archived)
            throw new DomainException("Course is already archived.");

        Status = CourseStatus.Archived;
        IsPublished = false;

        AddDomainEvent(new CourseArchivedEvent(Id, InstructorId, Title));
    }

    public Section AddSection(string title, int orderIndex)
    {
        if (Status == CourseStatus.Archived)
            throw new DomainException("Cannot add sections to an archived course.");

        if (_sections.Any(s => s.OrderIndex == orderIndex))
            throw new DomainException($"A section with order index {orderIndex} already exists.");

        var section = new Section(Id, title, orderIndex);
        _sections.Add(section);
        return section;
    }

    public void RemoveSection(Guid sectionId)
    {
        var section = _sections.FirstOrDefault(s => s.Id == sectionId)
            ?? throw new DomainException("Section not found.");

        if (Status == CourseStatus.Archived)
            throw new DomainException("Cannot remove sections from an archived course.");

        _sections.Remove(section);
    }

    public void RemoveReview(Guid reviewId)
    {
        var review = _reviews.FirstOrDefault(r => r.Id == reviewId)
            ?? throw new DomainException("Review not found.");

        _reviews.Remove(review);
    }

    public Review AddReview(Guid userId, int rating, string? comment)
    {
        if (Status != CourseStatus.Published)
            throw new DomainException("Cannot review an unpublished course.");

        if (_reviews.Any(r => r.UserId == userId))
            throw new DomainException("User has already reviewed this course.");

        var review = new Review(Id, userId, rating, comment);
        _reviews.Add(review);
        return review;
    }
}