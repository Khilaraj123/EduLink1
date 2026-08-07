using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Payments.Aggregates;
using EduLink.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EduLink.Persistence.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Payment entity, CancellationToken cancellationToken = default)
        {
            await _context.Payments.AddAsync(entity, cancellationToken);
        }

        public async Task AddRangeAsync(IEnumerable<Payment> entities, CancellationToken cancellationToken = default)
        {
            await _context.Payments.AddRangeAsync(entities, cancellationToken);
        }

        public async Task<bool> ExistsAsync(Expression<Func<Payment, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Payments.AnyAsync(predicate, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Payment>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Payment>> GetByCourseIdAsync(Guid courseId, CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .AsNoTracking()
                .Where(p => p.CourseId == courseId)
                .ToListAsync(cancellationToken);
        }

        public async Task<Payment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Payment>> GetByTransactionIdAsync(string transactionId, CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .AsNoTracking()
                .Where(p => p.GatewayTransactionId == transactionId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Payment>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .ToListAsync(cancellationToken);
        }

        public void Remove(Payment entity)
        {
            _context.Payments.Remove(entity);
        }

        public void RemoveRange(IEnumerable<Payment> entities)
        {
            _context.Payments.RemoveRange(entities);
        }

        public void Update(Payment entity)
        {
            _context.Payments.Update(entity);
        }

        public void UpdateRange(IEnumerable<Payment> entities)
        {
            _context.Payments.UpdateRange(entities);
        }
    }
}
