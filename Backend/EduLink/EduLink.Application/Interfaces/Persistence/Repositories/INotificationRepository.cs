using EduLink.Domain.Notifications.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface INotificationRepository : IBaseRepository<Notification>
    {
        Task<IReadOnlyCollection<Notification>> GetUnreadByUserIdAsync(Guid userId,
            CancellationToken cancellationToken = default);

        Task MarkAllAsReadAsync(CancellationToken cancellationToken = default);
    }
}
