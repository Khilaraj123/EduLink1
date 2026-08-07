using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Institutions.Aggregrates;
using EduLink.Persistence.Context;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Persistence.Repositories
{
    public class InstitutionRepository : IInstitutionRepository
    {
        private readonly ApplicationDbContext _context;

        public InstitutionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Institution entity, CancellationToken cancellationToken = default)
        {
            await _context.Institutions.AddAsync(entity, cancellationToken);
        }

        public async Task AddRangeAsync(IEnumerable<Institution> entities, CancellationToken cancellationToken = default)
        {
            await _context.Institutions.AddRangeAsync(entities, cancellationToken);
        }

        public async Task<bool> ExistsAsync(Expression<Func<Institution, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Institutions.AnyAsync(predicate, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Institution>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Institutions
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Institution>> GetByAdminUserAsync(Guid adminUserId, CancellationToken cancellationToken = default)
        {
            return await _context.Institutions
                .AsNoTracking()
                .Where(i => i.AdminUserId == adminUserId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Institution>> GetByDomainAsync(string Domain, CancellationToken cancellationToken = default)
        {
            return await _context.Institutions
                .AsNoTracking()
                .Where(i => i.Domain == Domain)
                .ToListAsync(cancellationToken);
        }

        public async Task<Institution?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Institutions
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        }

        public void Remove(Institution entity)
        {
            _context.Institutions.Remove(entity);
        }

        public void RemoveRange(IEnumerable<Institution> entities)
        {
            _context.Institutions.RemoveRange(entities);
        }

        public void Update(Institution entity)
        {
            _context.Institutions.Update(entity);
        }

        public void UpdateRange(IEnumerable<Institution> entities)
        {
            _context.Institutions.UpdateRange(entities);
        }
    }
}
