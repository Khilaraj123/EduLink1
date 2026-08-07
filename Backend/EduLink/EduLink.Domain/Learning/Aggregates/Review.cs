using EduLink.Domain.Common;

namespace EduLink.Domain.Learning.Aggregates;

public class Review : AuditableEntity
{
    private Review()
    {
        // EF Core
    }

    internal Review(Guid courseId, Guid userId, int rating, string? comment)
    {
        if (courseId == Guid.Empty)
            throw new DomainException("Course is required.");

        if (userId == Guid.Empty)
            throw new DomainException("User is required.");

        if (rating < 1 || rating > 5)
            throw new DomainException("Rating must be between 1 and 5.");

        CourseId = courseId;
        UserId = userId;
        Rating = rating;
        Comment = comment;
    }

    public Guid UserId { get; private set; }
    public Guid CourseId { get; private set; }
    public int Rating { get; private set; }
    public string? Comment { get; private set; }

    public void Update(int rating, string? comment)
    {
        if (rating < 1 || rating > 5)
            throw new DomainException("Rating must be between 1 and 5.");

        Rating = rating;
        Comment = comment;
    }
}