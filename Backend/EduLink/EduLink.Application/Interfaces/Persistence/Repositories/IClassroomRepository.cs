using EduLink.Domain.Classrooms.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface IClassroomRepository : IBaseRepository<Classroom>
    {
        Task<IReadOnlyCollection<Classroom>> GetByInstructorIdAsync(Guid instructorId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Classroom>> GetByInviteCodeAsync(string inviteCode, 
            CancellationToken cancellationToken = default);
    }
}
