namespace EduLink.Application.DTOs.Course
{
    public sealed record ReviewDto
    {
        public Guid Id { get; init; }
        public Guid UserId { get; init; }
        public Guid CourseId { get; init; }
        public int Rating { get; init; }
        public string Comment { get; init; } = string.Empty;
        public DateTime CreatedAt { get; init; }
    }
}
