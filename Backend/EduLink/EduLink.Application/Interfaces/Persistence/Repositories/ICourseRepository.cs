using EduLink.Domain.Learning.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface ICourseRepository : IBaseRepository<Course>
    {
        Task<Course?> GetBySlugAsync(
            string slug,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Course>> GetPublishedCoursesAsync(
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Course>> GetInstructorCoursesAsync(
            Guid instructorId,
            CancellationToken cancellationToken = default);

        Task<Course?> GetBySectionIdAsync(Guid sectionId, CancellationToken cancellationToken = default);

        Task<Course?> GetByLessonIdAsync(Guid lessonId,  CancellationToken cancellationToken = default);

        Task<Course?> GetByReviewIdAsync(Guid reviewId, CancellationToken cancellationToken = default);

        void MarkSectionAsAdded(Section section);

        void MarkLessonAsAdded(Lesson lesson);
    }
}