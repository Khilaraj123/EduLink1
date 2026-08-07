namespace EduLink.Domain.Common
{
    public abstract class AuditableEntity : AggregateRoot
    {
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; protected set; }

        public Guid? CreatedBy { get; protected set; }

        public Guid? UpdatedBy { get; protected set; }

        public void MarkUpdated(Guid? userId = null)
        {
            UpdatedAt = DateTime.UtcNow;
            UpdatedBy = userId;
        }
    }
}
