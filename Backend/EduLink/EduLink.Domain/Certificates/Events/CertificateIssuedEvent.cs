using EduLink.Domain.Common;

namespace EduLink.Domain.Certificates.Events
{
    public sealed record CertificateIssuedEvent(
    Guid CertificateId,
    Guid UserId,
    Guid CourseId) : IDomainEvent;
}
