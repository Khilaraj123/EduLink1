using EduLink.Domain.Assessments.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface IAssignmentRepository : IBaseRepository<Assignment>
    {
        Task<IReadOnlyCollection<Assignment>> GetByClassroomIdAsync(
            Guid classroomId,
            CancellationToken cancellationToken = default);

        Task<Assignment?> GetBySubmissionIdAsync(
             Guid submissionId,
             CancellationToken cancellationToken = default);

        void MarkSubmissionAsAdded(Submission submission);
    }
}