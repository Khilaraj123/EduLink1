using EduLink.Domain.Classrooms.Aggregates;
using EduLink.Domain.Common;

namespace EduLink.Domain.Classrooms.Events
{
    public record ClassroomCreatedEvent(Classroom Classroom) : IDomainEvent;
}
