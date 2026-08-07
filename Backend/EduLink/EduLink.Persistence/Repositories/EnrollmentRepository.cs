using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Enrollments.Aggregates;
using EduLink.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EduLink.Persistence.Repositories
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Enrollment entity, CancellationToken cancellationToken = default)
        {
            await _context.Enrollments.AddAsync(entity, cancellationToken);
        }

        public Task AddRangeAsync(IEnumerable<Enrollment> entities, CancellationToken cancellationToken = default)
        {
            return _context.Enrollments.AddRangeAsync(entities, cancellationToken);
        }

        public Task<bool> ExistsAsync(Expression<Func<Enrollment, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return _context.Enrollments.AnyAsync(predicate, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Enrollment>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Enrollments
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Enrollment>> GetByCourseIdAsync(Guid courseId, CancellationToken cancellationToken = default)
        {
            return await _context.Enrollments
                .Where(e => e.CourseId == courseId)
                .ToListAsync(cancellationToken);
        }

        public Task<Enrollment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _context.Enrollments
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Enrollment>> GetByStudentAndCourseAsync(Guid studentId, Guid courseId, CancellationToken cancellationToken = default)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .Where(e => e.StudentId == studentId && e.CourseId == courseId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Enrollment>> GetByStudentIdAsync(Guid studentId, CancellationToken cancellationToken = default)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .Where(e => e.StudentId == studentId)
                .ToListAsync(cancellationToken);
        }

        public void Remove(Enrollment entity)
        {
            _context.Enrollments.Remove(entity);
        }

        public void RemoveRange(IEnumerable<Enrollment> entities)
        {
            _context.Enrollments.RemoveRange(entities);
        }

        public void Update(Enrollment entity)
        {
            _context.Enrollments.Update(entity);
        }

        public void UpdateRange(IEnumerable<Enrollment> entities)
        {
            _context.Enrollments.UpdateRange(entities);
        }
    }
}
