using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Community.Aggregates;
using EduLink.Persistence.Context;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Persistence.Repositories
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly ApplicationDbContext _context;

        public QuestionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Question entity, CancellationToken cancellationToken = default)
        {
            await _context.Questions.AddAsync(entity, cancellationToken);
        }

        public async Task AddRangeAsync(IEnumerable<Question> entities, CancellationToken cancellationToken = default)
        {
           await _context.Questions
                .AddRangeAsync(entities, cancellationToken);
        }

        public async Task<bool> ExistsAsync(Expression<Func<Question, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Questions.AnyAsync(predicate, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Question>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Questions
                .AsNoTracking()
                .Include(q => q.Answers)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Question>> GetByAuthorIdAsync(
             Guid authorId,
             CancellationToken cancellationToken = default)
        {
            return await _context.Questions
                .AsNoTracking()
                .Where(q => q.AuthorId == authorId)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<Question?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Questions
                .AsNoTracking()
                .Include(q => q.Answers)
                .FirstOrDefaultAsync(q => q.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Question>> GetTrendingQuestionsAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Questions
                .AsNoTracking()
                .OrderByDescending(q => q.UpVoteCount)
                .ThenByDescending(q => q.CreatedAt)
                .Take(10)
                .ToListAsync(cancellationToken);
        }

        public void Remove(Question entity)
        {
            _context.Questions.Remove(entity);
        }

        public void RemoveRange(IEnumerable<Question> entities)
        {
            _context.Questions.RemoveRange(entities);
        }

        public async Task<IReadOnlyCollection<Question>> SearchAsync(string keyword, CancellationToken cancellationToken = default)
        {
            return await _context.Questions
                .AsNoTracking()
                .Where(q => q.Title.Contains(keyword) || q.Body.Contains(keyword))
                .ToListAsync(cancellationToken);
        }

        public void Update(Question entity)
        {
            _context.Questions.Update(entity);
        }

        public void UpdateRange(IEnumerable<Question> entities)
        {
            _context.Questions.UpdateRange(entities);
        }
    }
}
