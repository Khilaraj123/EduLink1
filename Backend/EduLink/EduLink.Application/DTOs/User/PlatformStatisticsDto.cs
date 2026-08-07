namespace EduLink.Application.DTOs.User
{
    public sealed record PlatformStatisticsDto
    {
        public int TotalUsers { get; init; }
        public int ActiveUsers { get; init; }
        public int InactiveUsers { get; init; }
        public int VerifiedUsers { get; init; }
        public int StudentCount { get; init; }
        public int InstructorCount { get; init; }
        public int AdminCount { get; init; }
        public int TotalCourses { get; init; }
        public int PublishedCourses { get; init; }
        public int TotalEnrollments { get; init; }
        public int CompletedEnrollments { get; init; }
    }
}
