using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Files.Aggregates;
using EduLink.Persistence.Context;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Persistence.Repositories
{
    public class FileAttachmentRepository : IFileAttachmentRepository
    {
        private readonly ApplicationDbContext _context;

        public FileAttachmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(FileAttachment entity, CancellationToken cancellationToken = default)
        {
            await _context.FileAttachments
                .AddAsync(entity, cancellationToken);
        }

        public async Task AddRangeAsync(IEnumerable<FileAttachment> entities, CancellationToken cancellationToken = default)
        {
            await _context.FileAttachments
                .AddRangeAsync(entities, cancellationToken);
        }

        public async Task<bool> ExistsAsync(Expression<Func<FileAttachment, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.FileAttachments
                .AnyAsync(predicate, cancellationToken);
        }

        public async Task<IReadOnlyCollection<FileAttachment>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.FileAttachments
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<FileAttachment>> GetByEntityAsync(Guid entityId, CancellationToken cancellationToken = default)
        {
            return await _context.FileAttachments
            .Where(f =>
                f.QuestionId == entityId ||
                f.AssignmentId == entityId ||
                f.SubmissionId == entityId ||
                f.LessonId == entityId)
            .ToListAsync(cancellationToken);
        }

        public async Task<FileAttachment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.FileAttachments
                .AsNoTracking()
                .FirstOrDefaultAsync(fa => fa.Id == id, cancellationToken);
        }

        public void Remove(FileAttachment entity)
        {
            _context.FileAttachments
                .Remove(entity);
        }

        public void RemoveRange(IEnumerable<FileAttachment> entities)
        {
            _context.FileAttachments
                .RemoveRange(entities);
        }

        public void Update(FileAttachment entity)
        {
            _context.FileAttachments
                .Update(entity);
        }

        public void UpdateRange(IEnumerable<FileAttachment> entities)
        {
            _context.FileAttachments
                .UpdateRange(entities);
        }
    }
}
