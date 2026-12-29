using EduLink.Domain.Common;

namespace EduLink.Domain.Assessments.Aggregates;

public class SubmissionCriterionScore : BaseEntity
{
    private SubmissionCriterionScore() { }

    public SubmissionCriterionScore(
        Guid submissionId,
        Guid criterionId,
        decimal pointsAwarded,
        string? comment = null)
    {
        if (submissionId == Guid.Empty)
            throw new DomainException("Submission is required.");

        if (criterionId == Guid.Empty)
            throw new DomainException("Criterion is required.");

        if (pointsAwarded < 0)
            throw new DomainException("Points awarded cannot be negative.");

        SubmissionId = submissionId;
        CriterionId = criterionId;
        PointsAwarded = pointsAwarded;
        Comment = comment?.Trim();
    }

    public Guid SubmissionId { get; private set; }
    public Guid CriterionId { get; private set; }
    public decimal PointsAwarded { get; private set; }
    public string? Comment { get; private set; }

    public void Update(decimal pointsAwarded, string? comment)
    {
        if (pointsAwarded < 0)
            throw new DomainException("Points awarded cannot be negative.");

        PointsAwarded = pointsAwarded;
        Comment = comment?.Trim();
    }
}
