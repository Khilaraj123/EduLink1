using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Assessments.Aggregates;
using EduLink.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EduLink.Persistence.Repositories
{
    public class AssignmentRepository : IAssignmentRepository, IBaseRepository<Assignment>
    {
        private readonly ApplicationDbContext _context;

        public AssignmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Assignment entity, CancellationToken cancellationToken = default)
        {
            await _context.Assignments.
                AddAsync(entity, cancellationToken);
        }

        public async Task AddRangeAsync(IEnumerable<Assignment> entities, CancellationToken cancellationToken = default)
        {
            await _context.Assignments
                .AddRangeAsync(entities, cancellationToken);
        }

        public async Task<bool> ExistsAsync(Expression<Func<Assignment, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Assignments
                .AnyAsync(predicate, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Assignment>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Assignments
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Assignment>> GetByClassroomIdAsync(Guid classroomId, CancellationToken cancellationToken = default)
        {
            return await _context.Assignments
                .Where(a => a.ClassroomId == classroomId)
                .ToListAsync(cancellationToken);
        }

        public async Task<Assignment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Assignments
                .Include(a => a.Submissions)
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<Assignment?> GetBySubmissionIdAsync(Guid submissionId, CancellationToken cancellationToken = default)
        {
            return await _context.Assignments
                .Include(a => a.Submissions)
                .FirstOrDefaultAsync(
                    a => a.Submissions.Any(s => s.Id == submissionId),
                    cancellationToken);
        }

        public void MarkSubmissionAsAdded(Submission submission)
        {
            _context.Entry(submission).State = EntityState.Added;
        }

        public void Remove(Assignment entity)
        {
            _context.Assignments
                .Remove(entity);
        }

        public void RemoveRange(IEnumerable<Assignment> entities)
        {
            _context.Assignments
                .RemoveRange(entities);
        }

        public void Update(Assignment entity)
        {
            _context.Assignments
                .Update(entity);
        }

        public void UpdateRange(IEnumerable<Assignment> entities)
        {
            _context.Assignments
                .UpdateRange(entities);
        }
    }
}

