namespace EduLink.Application.DTOs.Assignment;

public sealed record RubricDto
{
    public Guid Id { get; init; }
    public string Criteria { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal MaxPoints { get; init; }
}