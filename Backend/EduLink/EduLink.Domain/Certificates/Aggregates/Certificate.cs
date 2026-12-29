using EduLink.Domain.Common;

namespace EduLink.Domain.Certificates.Aggregates
{
    public class Certificate : AuditableEntity
    {
        private Certificate() { }
        public Certificate(
            Guid userId,
            Guid courseId,
            string verificationCode,
            string pdfUrl,
            DateTime createdAt,
            Guid? id = null)
        {
            if(string.IsNullOrWhiteSpace(verificationCode))
                throw new DomainException("Verification code is required.");
            
            if(string.IsNullOrWhiteSpace(pdfUrl))
                throw new DomainException("PDF URL is required.");

            if (id.HasValue && id.Value != Guid.Empty)
                Id = id.Value;

            UserId = userId;
            CourseId = courseId;
            VerificationCode = verificationCode;
            PdfUrl = pdfUrl;
            CreatedAt = createdAt;
        }
        public Guid UserId { get; private set; }
        public Guid CourseId { get; private set; }
        public string VerificationCode { get; private set; } = default!;
        public string PdfUrl { get; private set; } = default!;
        public DateTime IssuedAt { get; private set; } = DateTime.UtcNow;

        public void UpdatePdf(string newPdfUrl)
        {
            if (string.IsNullOrWhiteSpace(newPdfUrl))
                throw new DomainException("PDF URL cannot be empty.");
            PdfUrl = newPdfUrl;
        }
    }
}
