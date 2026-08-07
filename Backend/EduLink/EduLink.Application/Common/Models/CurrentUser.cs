namespace EduLink.Application.Common.Models
{
    public class CurrentUser
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsAuthenticated { get; set; }
        public bool IsVerified { get; set; }
    }
}
