namespace EduLink.Application.DTOs.Classroom;

public sealed record JoinClassroomDto
{
    public string InviteCode { get; init; } = string.Empty;
}
