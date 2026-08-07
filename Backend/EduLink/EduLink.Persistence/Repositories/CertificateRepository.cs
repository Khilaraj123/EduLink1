using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Certificates.Aggregates;
using EduLink.Persistence.Context;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Persistence.Repositories
{
    public class CertificateRepository : ICertificateRepository
    {
        private readonly ApplicationDbContext _context;

        public CertificateRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Certificate entity, CancellationToken cancellationToken = default)
        {
            await _context.Certificates
                .AddAsync(entity, cancellationToken);
        }

        public async Task AddRangeAsync(IEnumerable<Certificate> entities, CancellationToken cancellationToken = default)
        {
            await _context.Certificates
                .AddRangeAsync(entities, cancellationToken);
        }

        public async Task<bool> ExistsAsync(Expression<Func<Certificate, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Certificates
                .AnyAsync(predicate, cancellationToken);
        }
        

        public async Task<IReadOnlyCollection<Certificate>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Certificates
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Certificate?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Certificates
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }
        

        public async Task<IReadOnlyCollection<Certificate>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.Certificates
                .Where(c => c.UserId == userId)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Certificate>> GetByVerificationCodeAsync(string verificationCode, CancellationToken cancellationToken = default)
        {
            return await _context.Certificates
                .AsNoTracking()
                .Where(c => c.VerificationCode == verificationCode)
                .ToListAsync(cancellationToken);
        }

        public void Remove(Certificate entity)
        {
            _context.Certificates
                .Remove(entity);
        }

        public void RemoveRange(IEnumerable<Certificate> entities)
        {
            _context.Certificates
                .RemoveRange(entities);
        }

        public void Update(Certificate entity)
        {
            _context.Certificates
                .Update(entity);
        }

        public void UpdateRange(IEnumerable<Certificate> entities)
        {
            _context.Certificates
                .UpdateRange(entities);
        }
    }
}
