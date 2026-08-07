namespace EduLink.Application.DTOs.Classroom
{
    public sealed record ClassroomMemberDto
    {
        public Guid UserId { get; init; }
        public Guid ClassroomId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string? AvatarUrl { get; init; }
        public string Role { get; init; } = string.Empty;
        public DateTime JoinedAt { get; init; }
    }
}
