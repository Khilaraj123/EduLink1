using EduLink.Application.DTOs.Course;

namespace EduLink.Application.Interfaces.Services.Course;

public interface IEnrollmentService
{
    Task<EnrollmentDto> GetByIdAsync(
        Guid enrollmentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<EnrollmentDto>> GetByStudentIdAsync(
        Guid studentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<EnrollmentDto>> GetByCourseIdAsync(
        Guid courseId,
        CancellationToken cancellationToken = default);

    Task<EnrollmentDto> EnrollAsync(
        CreateEnrollmentDto request,
        CancellationToken cancellationToken = default);

    Task UpdateProgressAsync(
        Guid enrollmentId,
        decimal progressPercent,
        CancellationToken cancellationToken = default);
}