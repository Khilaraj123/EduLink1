using EduLink.Domain.Common;

namespace EduLink.Domain.Files.Events
{
    public sealed record FileUploadedEvent(
    Guid FileId,
    Guid UploadedById,
    string FileUrl,
    string FileName) : IDomainEvent;
}
