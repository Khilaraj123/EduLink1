namespace EduLink.Application.DTOs.User
{
    public sealed record UserActivityDto
    {
        public Guid UserId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public int CourseEnrollments { get; init; }
        public int CertificatesEarned { get; init; }
        public int QuestionsAsked { get; init; }
        public int AnswersGiven { get; init; }
        public int CoursesCreated { get; init; }
        public DateTime JoinedDate { get; init; }
        public DateTime LastActive { get; init; }
        public int FollowerCount { get; init; }
        public int FollowingCount { get; init; }
    }
}
