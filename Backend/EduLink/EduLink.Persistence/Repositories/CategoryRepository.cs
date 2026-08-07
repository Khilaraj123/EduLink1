using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Learning.Aggregates;
using EduLink.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EduLink.Persistence.Repositories;

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;

    public CategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Category?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Category>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .FirstOrDefaultAsync(c => c.Name == name, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Category>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Category entity,
        CancellationToken cancellationToken = default)
    {
        await _context.Categories.AddAsync(entity, cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<Category> entities,
        CancellationToken cancellationToken = default)
    {
        await _context.Categories.AddRangeAsync(entities, cancellationToken);
    }

    public void Update(Category entity)
    {
        _context.Categories.Update(entity);
    }

    public void Remove(Category entity)
    {
        _context.Categories.Remove(entity);
    }

    public void RemoveRange(IEnumerable<Category> entities)
    {
        _context.Categories.RemoveRange(entities);
    }

    public async Task<bool> ExistsAsync(
        Expression<Func<Category, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .AnyAsync(predicate, cancellationToken);
    }

    public void UpdateRange(IEnumerable<Category> entities)
    {
        _context.Categories.UpdateRange(entities);
    }
}