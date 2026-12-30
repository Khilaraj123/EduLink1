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

        public async Task<IReadOnlyCollection<Classroom>> GetVisibleToUserAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Classrooms
                .AsNoTracking()
                .Where(c =>
                    c.InstructorId == userId ||
                    _context.ClassroomMembers.Any(m => m.ClassroomId == c.Id && m.UserId == userId))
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
            var normalized = inviteCode.Trim().ToUpperInvariant();
            return await _context.Classrooms
                .AsNoTracking()
                .Where(c => c.InviteCode.ToUpper() == normalized)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> IsMemberAsync(
            Guid classroomId,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await _context.ClassroomMembers
                .AsNoTracking()
                .AnyAsync(m => m.ClassroomId == classroomId && m.UserId == userId, cancellationToken);
        }

        public async Task<IReadOnlyCollection<ClassroomMember>> GetMembersAsync(
            Guid classroomId,
            CancellationToken cancellationToken = default)
        {
            return await _context.ClassroomMembers
                .AsNoTracking()
                .Where(m => m.ClassroomId == classroomId)
                .OrderBy(m => m.JoinedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<Dictionary<Guid, int>> GetMemberCountsAsync(
            IEnumerable<Guid> classroomIds,
            CancellationToken cancellationToken = default)
        {
            var ids = classroomIds.Distinct().ToList();
            if (ids.Count == 0)
                return new Dictionary<Guid, int>();

            return await _context.ClassroomMembers
                .AsNoTracking()
                .Where(m => ids.Contains(m.ClassroomId))
                .GroupBy(m => m.ClassroomId)
                .Select(g => new { ClassroomId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.ClassroomId, x => x.Count, cancellationToken);
        }

        public async Task AddMemberAsync(
            ClassroomMember member,
            CancellationToken cancellationToken = default)
        {
            await _context.ClassroomMembers
                .AddAsync(member, cancellationToken);
        }

        public async Task<ClassroomMember?> GetMemberAsync(
            Guid classroomId,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await _context.ClassroomMembers
                .FirstOrDefaultAsync(m => m.ClassroomId == classroomId && m.UserId == userId, cancellationToken);
        }

        public void RemoveMember(ClassroomMember member)
        {
            _context.ClassroomMembers.Remove(member);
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
