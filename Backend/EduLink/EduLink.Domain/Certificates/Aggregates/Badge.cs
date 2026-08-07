using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Domain.Certificates.Aggregates
{
    public class Badge : AuditableEntity
    {
        private Badge() { }
        public Guid UserId { get; private set; }
        public BadgeType Type { get; private set; }
        public string Label { get; private set; } = default!;
        public Guid? CourseId { get; private set; }
        public DateTime AwardedAt { get; private set; } = DateTime.UtcNow;

        public Badge(
            Guid userId,
            BadgeType type,
            string label,
            Guid? courseId = null)
        {
            if(type == default(BadgeType))
                throw new DomainException("Badge type is required.");

            if(string.IsNullOrWhiteSpace(label))
                throw new DomainException("Badge label is required.");

            UserId = userId;
            Type = type;
            Label = label;
            CourseId = courseId;
        }
    }
}
