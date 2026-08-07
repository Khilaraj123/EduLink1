namespace EduLink.Application.DTOs.Course
{
    public sealed record SectionDto
    {
        public Guid Id { get; init; }
        public Guid CourseId { get; init; }
        public string Title { get; init; } = string.Empty;
        public int OrderIndex { get; init; }
        public IReadOnlyCollection<LessonDto> Lessons { get; init; } = [];
    }
}
