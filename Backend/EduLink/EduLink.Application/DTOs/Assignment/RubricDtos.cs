namespace EduLink.Application.DTOs.Assignment;

public sealed record RubricCriterionDto
{
    public Guid Id { get; init; }
    public Guid AssignmentId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal MaxPoints { get; init; }
    public int OrderIndex { get; init; }
}

public sealed record CreateRubricCriterionDto
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal MaxPoints { get; init; }
    public int OrderIndex { get; init; }
}

public sealed record CriterionScoreInputDto
{
    public Guid CriterionId { get; init; }
    public decimal Points { get; init; }
    public string? Comment { get; init; }
}

public sealed record RubricGradeRequestDto
{
    public IReadOnlyCollection<CriterionScoreInputDto> Scores { get; init; } = [];
    public string? Feedback { get; init; }
}

public sealed record ConfigureResubmissionDto
{
    public bool AllowResubmission { get; init; }
    public int MaxAttempts { get; init; } = 1;
}
