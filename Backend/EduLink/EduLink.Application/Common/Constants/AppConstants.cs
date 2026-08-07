namespace EduLink.Application.Common.Constants
{
    public static class AppConstants
    {
        public const string ApplicationName = "EduLink";
        public const string ApiVersion = "v1";
        public const int DefaultPageNumber = 1;
        public const int DefaultPageSize = 10;
        public const int MaxPageSize = 100;
        public const int MaxFileUploadSizeInMB = 100;
        public const int AccessTokenExpiryMinutes = 15;
        public const int RefreshTokenExpiryDays = 30;
        public const string DefaultCurrency = "NPR";
        public const string DefaultLanguage = "en";
        public const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
        public const string CorsPolicy = "CorsPolicy";
        public const string AuthorizationHeader = "Authorization";
        public const string BearerPrefix = "Bearer ";
        public const string DefaultAvatarUrl = "/images/default-avatar.png";
        public const string SystemUser = "System";

        //Pagination
        public static class Pagination
        {
            public const int MinPageSize = 1;
            public const int MaxPageSize = 100;
        }

        //Cache
        public static class Cache
        {
            public const int ShortExpirationMinutes = 5;
            public const int MediumExpirationMinutes = 30;
            public const int LongExpirationHours = 6;
        }

        //File Types
        public static class FileTypes
        {
            public static readonly string[] ImageExtensions = 
            [
                ".jpg",
                ".jpeg",
                ".png",
                ".gif",
                ".webp"
            ];

            public static readonly string[] DocumentExtensions =
            [
                ".pdf",
                ".doc",
                ".docx",
                ".ppt",
                ".pptx",
                ".xls",
                ".xlsx"
            ];

            public static readonly string[] VideoExtensions =
            [
                ".mp4",
                ".mov",
                ".avi",
                ".mkv",
                ".webm"
            ];
        }
    }
}
