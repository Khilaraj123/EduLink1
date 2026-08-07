using EduLink.Domain.Payments.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface IPaymentRepository : IBaseRepository<Payment>
    {
        Task<IReadOnlyCollection<Payment>> GetByUserIdAsync(Guid userId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Payment>> GetByCourseIdAsync(Guid courseId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Payment>> GetByTransactionIdAsync(string transactionId,
            CancellationToken cancellationToken = default);
    }
}
