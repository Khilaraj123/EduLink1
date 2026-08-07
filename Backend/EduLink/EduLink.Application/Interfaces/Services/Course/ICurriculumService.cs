using EduLink.Application.DTOs.Course;

namespace EduLink.Application.Interfaces.Services.Course
{
    public interface ICurriculumService
    {
        Task<IReadOnlyCollection<SectionDto>> GetSectionsAsync(
            Guid courseId,
            CancellationToken cancellationToken = default);

        Task<SectionDto> AddSectionAsync(
            Guid courseId,
            CreateSectionDto request,
            CancellationToken cancellationToken = default);

        Task<SectionDto> UpdateSectionAsync(
            Guid sectionId,
            UpdateSectionDto request,
            CancellationToken cancellationToken = default);

        Task DeleteSectionAsync(
            Guid sectionId,
            CancellationToken cancellationToken = default);

        Task<LessonDto> AddLessonAsync(
            Guid sectionId,
            CreateLessonDto request,
            CancellationToken cancellationToken = default);

        Task<LessonDto> UpdateLessonAsync(
            Guid lessonId,
            UpdateLessonDto request,
            CancellationToken cancellationToken = default);

        Task DeleteLessonAsync(
            Guid lessonId,
            CancellationToken cancellationToken = default);
    }
}
