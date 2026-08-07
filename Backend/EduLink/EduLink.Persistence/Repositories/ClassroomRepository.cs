using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Classrooms.Aggregates;
using EduLink.Persistence.Context;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Persistence.Repositories
{
    public class ClassroomRepository : IClassroomRepository
    {
        private readonly ApplicationDbContext _context;

        public ClassroomRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Classroom entity, CancellationToken cancellationToken = default)
        {
            await _context.Classrooms
                .AddAsync(entity, cancellationToken);
        }

        public async Task AddRangeAsync(IEnumerable<Classroom> entities, CancellationToken cancellationToken = default)
        {
            await _context.Classrooms
                .AddRangeAsync(entities, cancellationToken);
        }

        public async Task<bool> ExistsAsync(Expression<Func<Classroom, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Classrooms
                .AnyAsync(predicate, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Classroom>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Classrooms
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Classroom?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Classrooms
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Classroom>> GetByInstructorIdAsync(Guid instructorId, CancellationToken cancellationToken = default)
        {
            return await _context.Classrooms
                .AsNoTracking()
                .Where(c => c.InstructorId == instructorId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Classroom>> GetByInviteCodeAsync(string inviteCode, CancellationToken cancellationToken = default)
        {
            return await _context.Classrooms
                .AsNoTracking()
                .Where(c => c.InviteCode == inviteCode)
                .ToListAsync(cancellationToken);
        }

        public void Remove(Classroom entity)
        {
            _context.Classrooms.Remove(entity);
        }

        public void RemoveRange(IEnumerable<Classroom> entities)
        {
            _context.Classrooms.RemoveRange(entities);
        }

        public void Update(Classroom entity)
        {
            _context.Classrooms.Update(entity);
        }

        public void UpdateRange(IEnumerable<Classroom> entities)
        {
            _context.Classrooms.UpdateRange(entities);
        }
    }
}
