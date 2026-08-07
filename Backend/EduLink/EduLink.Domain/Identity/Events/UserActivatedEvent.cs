using EduLink.Domain.Identity.Aggregates;

namespace EduLink.Domain.Identity.Events
{
    public record UserActivatedEvent(User User);
}
