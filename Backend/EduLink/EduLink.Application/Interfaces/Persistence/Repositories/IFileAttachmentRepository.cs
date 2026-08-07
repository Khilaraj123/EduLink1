using EduLink.Domain.Files.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface IFileAttachmentRepository : IBaseRepository<FileAttachment>
    {
        Task<IReadOnlyCollection<FileAttachment>> GetByEntityAsync(Guid entityId,
            CancellationToken cancellationToken = default);
    }
}
