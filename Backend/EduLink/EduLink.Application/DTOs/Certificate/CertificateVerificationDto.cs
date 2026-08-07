namespace EduLink.Application.DTOs.Certificate
{
    public sealed record CertificateVerificationDto
    {
        public bool IsValid { get; init; }
        public Guid CertificateId { get; init; }
        public string UserName { get; init; } = string.Empty;
        public string CourseName { get; init; } = string.Empty;
        public DateTime IssuedDate { get; init; }
        public string VerificationCode { get; init; } = string.Empty;
    }
}
