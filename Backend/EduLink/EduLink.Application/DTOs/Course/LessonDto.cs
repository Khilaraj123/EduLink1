using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.DTOs.Course
{
    public sealed record LessonDto
    {
        public Guid Id { get; init; }
        public Guid SectionId { get; init; }
        public string Title { get; init; } = string.Empty;
        public LessonType Type { get; init; }
        public string Content { get; init; } = string.Empty;
        public string? VideoUrl { get; init; }
        public int DurationInSeconds { get; init; }
        public bool IsFree { get; init; }
        public int OrderIndex { get; init; }
    }
}
