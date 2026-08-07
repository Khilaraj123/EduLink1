namespace EduLink.Application.DTOs.Auth
{
    public sealed record RegisterDto
    {
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public string ConfirmPassword { get; init; } = string.Empty;
        public string Role { get; init; } = string.Empty;
        public bool AcceptTerms { get; init; }
    }
}
