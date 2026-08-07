using EduLink.Domain.Common;

namespace EduLink.Domain.Files.Events
{
    public sealed record FileDeletedEvent(
    Guid FileId,
    Guid DeletedById,
    string FileUrl) : IDomainEvent;
}
