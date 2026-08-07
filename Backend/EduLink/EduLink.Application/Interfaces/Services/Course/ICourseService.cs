using EduLink.Application.DTOs.Course;

namespace EduLink.Application.Interfaces.Services.Course;

public interface ICourseService
{
    Task<IReadOnlyCollection<CourseDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<CourseDetailDto> GetByIdAsync(
        Guid courseId,
        CancellationToken cancellationToken = default);

    Task<CourseDto> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<CourseDto>> GetPublishedAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<CourseDto>> GetByInstructorAsync(
        Guid instructorId,
        CancellationToken cancellationToken = default);

    Task<CourseDto> CreateAsync(
        CreateCourseDto request,
        CancellationToken cancellationToken = default);

    Task<CourseDto> UpdateAsync(
        Guid courseId,
        UpdateCourseDto request,
        CancellationToken cancellationToken = default);

    Task PublishAsync(
        Guid courseId,
        CancellationToken cancellationToken = default);

    Task ArchiveAsync(
        Guid courseId,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid courseId,
        CancellationToken cancellationToken = default);
}