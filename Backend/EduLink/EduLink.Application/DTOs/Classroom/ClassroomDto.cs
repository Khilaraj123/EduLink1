namespace EduLink.Application.DTOs.Classroom
{
    public sealed record ClassroomDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string InviteCode { get; init; } = string.Empty;
        public Guid InstructorId { get; init; }
        public Guid? CourseId { get; init; }
        public bool IsActive { get; init; }
        public DateTime CreatedAt { get; init; }
        public int MemberCount { get; init; }
    }
}
