using EduLink.Application.DTOs.Assignment;

namespace EduLink.Application.Interfaces.Services.Assignment
{
    public interface ISubmissionService
    {
        Task<SubmissionDto> GetByIdAsync(Guid submissionId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<SubmissionDto>> GetByAssignmentIdAsync(
            Guid assignmentId,
            CancellationToken cancellationToken = default);

        Task<int> GetSubmissionCountByAssignmentIdAsync(
            Guid assignmentId,
            CancellationToken cancellationToken = default);

        Task<SubmissionDto> GetByStudentAndAssignmentAsync(
            Guid studentId,
            Guid assignmentId,
            CancellationToken cancellationToken = default);

        Task<SubmissionDto> SubmitAsync(
            CreateSubmissionDto dto,
            CancellationToken cancellationToken = default);

        Task<SubmissionDto> GradeAsync(
            Guid submissionId,
            GradeSubmissionDto dto,
            CancellationToken cancellationToken = default);
    }
}
