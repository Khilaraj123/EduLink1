using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.DTOs.Course
{
    public record CourseDto
    {
        public Guid Id { get; init; }
        public Guid InstructorId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Slug { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string? ThumbnailUrl { get; init; }
        public decimal Price { get; init; }
        public string Currency { get; init; } = "USD";
        public CourseLevel Level { get; init; }
        public CourseStatus Status { get; init; }
        public string Language { get; init; } = "en";
        public IReadOnlyCollection<string> Tags { get; init; } = [];
        public int TotalDurationSeconds { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
