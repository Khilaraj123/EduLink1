namespace EduLink.Application.DTOs.Certificate;

public record BadgeDefinitionDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = default!;
    public string Description { get; init; } = default!;
    public string Type { get; init; } = default!;
}
