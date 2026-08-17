namespace EduLink.Application.DTOs.Certificate;

public record BadgeDto
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string Type { get; init; } = default!;
    public string Label { get; init; } = default!;
    public Guid? CourseId { get; init; }
    public DateTime AwardedAt { get; init; }
}
