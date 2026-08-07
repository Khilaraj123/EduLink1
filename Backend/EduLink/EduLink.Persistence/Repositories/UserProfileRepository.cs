using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Profiles.Aggregates;
using EduLink.Persistence.Context;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Persistence.Repositories
{
    public class UserProfileRepository : IUserProfileRepository
    {
        private readonly ApplicationDbContext _context;

        public UserProfileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(UserProfile entity, CancellationToken cancellationToken = default)
        {
            await _context.Profiles.AddAsync(entity, cancellationToken);
        }

        public async Task AddRangeAsync(IEnumerable<UserProfile> entities, CancellationToken cancellationToken = default)
        {
            await _context.Profiles.AddRangeAsync(entities, cancellationToken);
        }

        public async Task<bool> ExistsAsync(Expression<Func<UserProfile, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Profiles.AnyAsync(predicate, cancellationToken);
        }
        

        public async Task<IReadOnlyCollection<UserProfile>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Profiles.ToListAsync(cancellationToken);
        }

        public async Task<UserProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Profiles.FindAsync(id, cancellationToken);
        }

        public async Task<IReadOnlyCollection<UserProfile>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.Profiles
                .Where(p => p.UserId == userId)
                .ToListAsync(cancellationToken);
        }
        

        public void Remove(UserProfile entity)
        {
            _context.Profiles.Remove(entity);
        }

        public void RemoveRange(IEnumerable<UserProfile> entities)
        {
            _context.Profiles.RemoveRange(entities);
        }

        public void Update(UserProfile entity)
        {
            _context.Profiles.Update(entity);
        }

        public void UpdateRange(IEnumerable<UserProfile> entities)
        {
            _context.Profiles.UpdateRange(entities);
        }
    }
}
