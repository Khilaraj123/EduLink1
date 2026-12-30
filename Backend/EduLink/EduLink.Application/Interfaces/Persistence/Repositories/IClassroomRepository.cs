using EduLink.Domain.Classrooms.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface IClassroomRepository : IBaseRepository<Classroom>
    {
        Task<IReadOnlyCollection<Classroom>> GetVisibleToUserAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Classroom>> GetByInstructorIdAsync(Guid instructorId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Classroom>> GetByInviteCodeAsync(string inviteCode,
            CancellationToken cancellationToken = default);

        Task<bool> IsMemberAsync(
            Guid classroomId,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<ClassroomMember>> GetMembersAsync(
            Guid classroomId,
            CancellationToken cancellationToken = default);

        Task<Dictionary<Guid, int>> GetMemberCountsAsync(
            IEnumerable<Guid> classroomIds,
            CancellationToken cancellationToken = default);

        Task AddMemberAsync(
            ClassroomMember member,
            CancellationToken cancellationToken = default);

        Task<ClassroomMember?> GetMemberAsync(
            Guid classroomId,
            Guid userId,
            CancellationToken cancellationToken = default);

        void RemoveMember(ClassroomMember member);
    }
}
