namespace EduLink.Application.Common.Models
{
    public class Error
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Field { get; set; }
        public static Error Failure(string code, string message)
        {
            return new Error
            {
                Code = code,
                Message = message
            };
        }

        public static Error Validation(string field, string message)
        {
            return new Error
            {
                Code = "Validation",
                Field = field,
                Message = message
            };
        }
    }
}
