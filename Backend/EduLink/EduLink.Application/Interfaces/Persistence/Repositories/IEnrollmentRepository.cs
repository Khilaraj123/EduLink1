using EduLink.Domain.Enrollments.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface IEnrollmentRepository : IBaseRepository<Enrollment>
    {
        Task<IReadOnlyCollection<Enrollment>> GetByStudentIdAsync(Guid studentId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Enrollment>> GetByCourseIdAsync(Guid courseId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Enrollment>> GetByStudentAndCourseAsync(Guid studentId, 
            Guid courseId, 
            CancellationToken cancellationToken = default);
    }
}
