using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Certificates.Aggregates;
using EduLink.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EduLink.Persistence.Repositories
{
    public class BadgeRepository : IBadgeRepository
    {
        private readonly ApplicationDbContext _context;

        public BadgeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Badge entity, CancellationToken cancellationToken = default)
        {
            await _context.Badges.AddAsync(entity, cancellationToken);
        }

        public async Task AddRangeAsync(IEnumerable<Badge> entities, CancellationToken cancellationToken = default)
        {
            await _context.Badges.AddRangeAsync(entities, cancellationToken);
        }

        public async Task<bool> ExistsAsync(Expression<Func<Badge, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Badges
                .AnyAsync(predicate, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Badge>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Badges.ToListAsync(cancellationToken);
        }

        public async Task<Badge?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Badges
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Badge>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.Badges
                .AsNoTracking()
                .Where(b => b.UserId == userId)
                .ToListAsync(cancellationToken);
        }

        public void Remove(Badge entity)
        {
            _context.Badges.Remove(entity);
        }

        public void RemoveRange(IEnumerable<Badge> entities)
        {
            _context.Badges.RemoveRange(entities);
        }

        public void Update(Badge entity)
        {
            _context.Badges.Update(entity);
        }

        public void UpdateRange(IEnumerable<Badge> entities)
        {
            _context.Badges.UpdateRange(entities);
        }
    }
}
