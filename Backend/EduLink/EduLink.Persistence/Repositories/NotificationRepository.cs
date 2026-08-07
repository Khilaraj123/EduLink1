using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Notifications.Aggregates;
using EduLink.Persistence.Context;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Persistence.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ApplicationDbContext _context;

        public NotificationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Notification entity, CancellationToken cancellationToken = default)
        {
            await _context.Notifications.AddAsync(entity, cancellationToken);
        }

        public async Task AddRangeAsync(IEnumerable<Notification> entities, CancellationToken cancellationToken = default)
        {
            await _context.Notifications.AddRangeAsync(entities, cancellationToken);
        }

        public async Task<bool> ExistsAsync(Expression<Func<Notification, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Notifications.AnyAsync(predicate, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Notification>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Notifications.ToListAsync(cancellationToken);
        }

        public async Task<Notification?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Notifications.FindAsync(id, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Notification>> GetUnreadByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync(cancellationToken);
        }

        public async Task MarkAllAsReadAsync(CancellationToken cancellationToken = default)
        {
            var unreadNotifications = await _context.Notifications.Where(n => !n.IsRead).ToListAsync(cancellationToken);
            foreach (var notification in unreadNotifications)
            {
                notification.MarkAsRead();
            }
            await _context.SaveChangesAsync(cancellationToken);
        }

        public void Remove(Notification entity)
        {
            _context.Notifications.Remove(entity);
        }

        public void RemoveRange(IEnumerable<Notification> entities)
        {
            _context.Notifications.RemoveRange(entities);
        }

        public void Update(Notification entity)
        {
            _context.Notifications.Update(entity);
        }

        public void UpdateRange(IEnumerable<Notification> entities)
        {
            _context.Notifications.UpdateRange(entities);
        }
    }
}
