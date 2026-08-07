namespace EduLink.Application.DTOs.User;

public sealed record UpdateUserDto
{
    public string FullName { get; init; } = string.Empty;
    public string? Bio { get; init; }
    public string? AvatarUrl { get; init; }
}