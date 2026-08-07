namespace EduLink.Application.Common.Constants
{
    public static class CacheKeys
    {
        public const string UserProfile = "user:profile";
        public const string Course = "course";
        public const string CourseList = "course:list";
        public const string Classroom = "classroom";
        public const string Assignment = "assignment";
        public const string Notification = "notification";
        public const string Dashboard = "dashboard";

        public static string UserProfileKey(Guid userId) => $"{UserProfile}:{userId}";
        public static string CourseKey(Guid courseId) => $"{Course}:{courseId}";
        public static string ClassroomKey(Guid classroomId) => $"{Classroom}:{classroomId}";
        public static string AssignmentKey(Guid assignmentId) => $"{Assignment}:{assignmentId}";
        public static string NotificationKey(Guid userId) => $"{Notification} {userId}";
    }
}
