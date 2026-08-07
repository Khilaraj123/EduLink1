
namespace EduLink.Domain.Common
{
    public abstract class AggregateRoot : BaseEntity
    {
        protected void RaiseDomainEvent(IDomainEvent domainEvent)
        {
            AddDomainEvent(domainEvent);
        }
    }
}
