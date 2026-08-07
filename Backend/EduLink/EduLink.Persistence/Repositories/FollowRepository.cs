using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Domain.Identity.Aggregates;
using EduLink.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EduLink.Persistence.Repositories;

public sealed class FollowRepository : IFollowRepository
{
    private readonly ApplicationDbContext _context;

    public FollowRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Follow?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Follow>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsFollowingAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .AnyAsync(f => f.FollowerId == followerId && f.FollowingId == followingId,
                cancellationToken);
    }

    public async Task<Follow?> GetFollowAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<Guid>> GetFollowersAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .AsNoTracking()
            .Where(f => f.FollowingId == userId)
            .Select(f => f.FollowerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Guid>> GetFollowingAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .AsNoTracking()
            .Where(f => f.FollowerId == userId)
            .Select(f => f.FollowingId)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetFollowerCountAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .CountAsync(f => f.FollowingId == userId, cancellationToken);
    }

    public async Task<int> GetFollowingCountAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .CountAsync(f => f.FollowerId == userId, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Guid>> GetFollowersAsync(
        Guid userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .AsNoTracking()
            .Where(f => f.FollowingId == userId)
            .OrderByDescending(f => f.FollowedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(f => f.FollowerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Guid>> GetFollowingAsync(
        Guid userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .AsNoTracking()
            .Where(f => f.FollowerId == userId)
            .OrderByDescending(f => f.FollowedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(f => f.FollowingId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Follow entity,
        CancellationToken cancellationToken = default)
    {
        await _context.Follows.AddAsync(entity, cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<Follow> entities,
        CancellationToken cancellationToken = default)
    {
        await _context.Follows.AddRangeAsync(entities, cancellationToken);
    }

    public void Update(Follow entity)
    {
        _context.Follows.Update(entity);
    }

    public void Remove(Follow entity)
    {
        _context.Follows.Remove(entity);
    }

    public void RemoveRange(IEnumerable<Follow> entities)
    {
        _context.Follows.RemoveRange(entities);
    }

    public async Task<bool> ExistsAsync(
        Expression<Func<Follow, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .AnyAsync(predicate, cancellationToken);
    }

    public void UpdateRange(IEnumerable<Follow> entities)
    {
        _context.Follows.UpdateRange(entities);
    }
}