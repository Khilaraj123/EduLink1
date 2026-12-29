using EduLink.Domain.Common;

namespace EduLink.Domain.Assessments.Aggregates;

public class RubricCriterion : BaseEntity
{
    private RubricCriterion() { }

    public RubricCriterion(
        Guid assignmentId,
        string title,
        string? description,
        decimal maxPoints,
        int orderIndex)
    {
        if (assignmentId == Guid.Empty)
            throw new DomainException("Assignment is required.");

        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Criterion title is required.");

        if (maxPoints <= 0)
            throw new DomainException("Criterion max points must be greater than zero.");

        if (orderIndex < 0)
            throw new DomainException("Order index cannot be negative.");

        AssignmentId = assignmentId;
        Title = title.Trim();
        Description = description?.Trim();
        MaxPoints = maxPoints;
        OrderIndex = orderIndex;
    }

    public Guid AssignmentId { get; private set; }
    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }
    public decimal MaxPoints { get; private set; }
    public int OrderIndex { get; private set; }

    public void Update(string title, string? description, decimal maxPoints, int orderIndex)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Criterion title is required.");

        if (maxPoints <= 0)
            throw new DomainException("Criterion max points must be greater than zero.");

        if (orderIndex < 0)
            throw new DomainException("Order index cannot be negative.");

        Title = title.Trim();
        Description = description?.Trim();
        MaxPoints = maxPoints;
        OrderIndex = orderIndex;
    }
}
