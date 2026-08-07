namespace EduLink.Application.Common.Constants
{
    public static class Roles
    {
        public const string Student = "Student";
        public const string Instructor = "Instructor";
        public const string PlatformAdmin = "PlatformAdmin";
        public const string InstitutionAdmin = "InstitutionAdmin";
        public const string Moderator = "Moderator";

        public static readonly string[] AllRoles =
            [
                Student, Instructor, PlatformAdmin, InstitutionAdmin, Moderator
            ];
    }
}
