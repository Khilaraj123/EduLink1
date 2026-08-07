using EduLink.Application.DTOs.Assignment;

namespace EduLink.Application.Interfaces.Services.Assignment
{
    public interface IAssignmentService
    {
        Task<AssignmentDto> GetByIdAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<AssignmentDto>> GetByClassroomIdAsync(
            Guid classroomId,
            CancellationToken cancellationToken = default);

        Task<AssignmentDto> CreateAsync(
             CreateAssignmentDto dto, CancellationToken cancellationToken = default);

        Task<AssignmentDto> UpdateAsync(
            Guid assignmentId,
            UpdateAssignmentDto dto,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            Guid assignmentId,
            CancellationToken cancellationToken = default);
    }
}
