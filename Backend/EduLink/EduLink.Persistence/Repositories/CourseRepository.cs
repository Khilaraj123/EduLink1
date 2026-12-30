using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Learning.Aggregates;
using EduLink.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EduLink.Persistence.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Course?> GetBySectionIdAsync(
            Guid sectionId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Courses
                .Include(c => c.Sections)
                    .ThenInclude(s => s.Lessons)
                .FirstOrDefaultAsync(c => c.Sections.Any(s => s.Id == sectionId), cancellationToken);
        }

        public async Task<Course?> GetByLessonIdAsync(
            Guid lessonId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Courses
                .Include(c => c.Sections)
                    .ThenInclude(s => s.Lessons)
                .FirstOrDefaultAsync(
                    c => c.Sections.Any(s => s.Lessons.Any(l => l.Id == lessonId)),
                    cancellationToken);
        }
        public async Task AddAsync(Course entity, CancellationToken cancellationToken = default)
        {
            await _context.Courses
                .AddAsync(entity, cancellationToken)
                .ConfigureAwait(false);
        }

        public async Task AddRangeAsync(IEnumerable<Course> entities, CancellationToken cancellationToken = default)
        {
            await _context.Courses
                .AddRangeAsync(entities, cancellationToken)
                .ConfigureAwait(false);
        }

        public async Task<bool> ExistsAsync(Expression<Func<Course, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Courses
                .AnyAsync(predicate, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Course>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Courses
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
        

        public async Task<Course?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Courses
                .Include(c => c.Sections)
                    .ThenInclude(s => s.Lessons)
                .Include(c => c.Reviews)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task<Course?> GetByReviewIdAsync(Guid reviewId, CancellationToken cancellationToken = default)
        {
            return await _context.Courses
                .Include(c => c.Reviews)
                .FirstOrDefaultAsync(c => c.Reviews.Any(r => r.Id == reviewId), cancellationToken);
        }

        public async Task<Course?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
        {
            return await _context.Courses
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Slug == slug, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Course>> GetInstructorCoursesAsync(Guid instructorId, CancellationToken cancellationToken = default)
        {
            return await _context.Courses
                .AsNoTracking()
                .Where(c => c.InstructorId == instructorId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Course>> GetPublishedCoursesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Courses
                .AsNoTracking()
                .Where(c => c.IsPublished)
                .ToListAsync(cancellationToken);
        }

        public void Remove(Course entity)
        {
            _context.Courses.Remove(entity);
        }

        public void RemoveRange(IEnumerable<Course> entities)
        {
            _context.Courses.RemoveRange(entities);
        }

        public void Update(Course entity)
        {
            _context.Courses.Update(entity);
        }

        public void UpdateRange(IEnumerable<Course> entities)
        {
            _context.Courses.UpdateRange(entities);
        }

        public void MarkSectionAsAdded(Section section)
        {
            _context.Entry(section).State = EntityState.Added;
        }

        public void MarkLessonAsAdded(Lesson lesson)
        {
            _context.Entry(lesson).State = EntityState.Added;
        }
    }
}
