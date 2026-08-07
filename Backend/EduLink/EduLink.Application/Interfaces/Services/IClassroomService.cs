using EduLink.Application.DTOs.Classroom;

namespace EduLink.Application.Interfaces.Services;

public interface IClassroomService
{
    Task<IReadOnlyCollection<ClassroomDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ClassroomDto> GetByIdAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ClassroomDto>> GetByInstructorIdAsync(
        Guid instructorId,
        CancellationToken cancellationToken = default);

    Task<ClassroomDto> GetByInviteCodeAsync(
        string inviteCode,
        CancellationToken cancellationToken = default);

    Task<ClassroomDto> CreateAsync(
        CreateClassroomDto request,
        CancellationToken cancellationToken = default);

    Task<ClassroomDto> UpdateAsync(
        Guid classroomId,
        UpdateClassroomDto request,
        CancellationToken cancellationToken = default);

    Task ActivateAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default);
}