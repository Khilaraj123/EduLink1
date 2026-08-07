namespace EduLink.Application.DTOs.User
{
    public sealed record UserStatisticsDto
    {
        public Guid UserId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public int TotalEnrollments { get; init; }
        public int CompletedCourses { get; init; }
        public decimal AverageProgress { get; init; }
        public int TotalCertificates { get; init; }
        public int CommunityContributions { get; init; }
        public int CoursesCreated { get; init; }
        public int TotalStudents { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
