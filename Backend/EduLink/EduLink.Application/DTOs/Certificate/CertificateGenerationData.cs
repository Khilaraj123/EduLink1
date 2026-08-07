namespace EduLink.Application.DTOs.Certificate
{
    public sealed record CertificateGenerationData
    {
        public string StudentName { get; init; } = string.Empty;
        public string CourseName { get; init; } = string.Empty;
        public string VerificationCode { get; init; } = string.Empty;
        public DateTime IssuedDate { get; init; }
        public string InstructorName { get; init; } = string.Empty;
        public Guid CertificateId { get; init; }
    }
}
