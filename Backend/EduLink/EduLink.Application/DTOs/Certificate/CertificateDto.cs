namespace EduLink.Application.DTOs.Certificate;

public sealed record CertificateDto
{
    public Guid Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public Guid CourseId { get; init; }
    public string CourseName { get; init; } = string.Empty;
    public string PdfUrl { get; init; } = string.Empty;
    public string CertificateNumber { get; init; } = string.Empty;
    public string VerificationCode { get; init; } = string.Empty;
    public DateTime IssuedAt { get; init; }
    public string CertificateUrl { get; init; } = string.Empty;
}