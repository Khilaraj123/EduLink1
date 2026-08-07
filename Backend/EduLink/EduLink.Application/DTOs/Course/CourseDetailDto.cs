namespace EduLink.Application.DTOs.Course
{
    public sealed record CourseDetailDto : CourseDto
    {
        public IReadOnlyCollection<SectionDto> Sections { get; init; } = [];

        public IReadOnlyCollection<ReviewDto> Reviews { get; init; } = [];

        public double AverageRating { get; init; }

        public int EnrollmentCount { get; init; }
    }
}
