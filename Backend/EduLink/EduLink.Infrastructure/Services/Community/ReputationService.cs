using EduLink.Application.DTOs.Community;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.Community;
using EduLink.Domain.Certificates.Aggregates;
using EduLink.Domain.Community.Aggregates;
using EduLink.Domain.SharedKernel.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Community;

public sealed class ReputationService : IReputationService
{
    private static readonly (int Threshold, BadgeType BadgeType, string Label)[] BadgeMilestones =
    [
        (50, BadgeType.HelpfulStudent, "Helpful Student"),
        (150, BadgeType.CommunityContributor, "Community Contributor"),
        (500, BadgeType.TopPerformer, "Top Performer")
    ];

    private readonly IApplicationDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ReputationService> _logger;

    public ReputationService(
        IApplicationDbContext dbContext,
        IUnitOfWork unitOfWork,
        ILogger<ReputationService> logger)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task AwardAsync(
        Guid userId,
        int points,
        ReputationReason reason,
        string sourceType,
        Guid sourceId,
        bool idempotent = false,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty || points == 0)
            return;

        if (idempotent)
        {
            var exists = await _dbContext.ReputationTransactions.AnyAsync(
                r => r.UserId == userId &&
                     r.Reason == reason &&
                     r.SourceType == sourceType &&
                     r.SourceId == sourceId,
                cancellationToken);

            if (exists)
                return;
        }

        var transaction = new ReputationTransaction(userId, points, reason, sourceType, sourceId);
        await _dbContext.ReputationTransactions.AddAsync(transaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await EvaluateBadgesAsync(userId, cancellationToken);
    }

    public async Task<ReputationSummaryDto> GetSummaryAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var total = await _dbContext.ReputationTransactions
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .SumAsync(r => (int?)r.Points, cancellationToken) ?? 0;

        var usersAbove = await _dbContext.ReputationTransactions
            .AsNoTracking()
            .GroupBy(r => r.UserId)
            .Select(g => new { UserId = g.Key, Points = g.Sum(x => x.Points) })
            .CountAsync(x => x.Points > total, cancellationToken);

        var recent = await _dbContext.ReputationTransactions
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .Take(20)
            .Select(r => new ReputationTransactionDto
            {
                Id = r.Id,
                Points = r.Points,
                Reason = r.Reason,
                SourceType = r.SourceType,
                SourceId = r.SourceId,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new ReputationSummaryDto
        {
            UserId = userId,
            TotalPoints = total,
            Rank = usersAbove + 1,
            RecentTransactions = recent
        };
    }

    public async Task<IReadOnlyCollection<ReputationLeaderboardEntryDto>> GetLeaderboardAsync(
        int top = 10,
        CancellationToken cancellationToken = default)
    {
        var limit = Math.Clamp(top, 1, 100);

        var scores = await _dbContext.ReputationTransactions
            .AsNoTracking()
            .GroupBy(r => r.UserId)
            .Select(g => new { UserId = g.Key, TotalPoints = g.Sum(x => x.Points) })
            .OrderByDescending(x => x.TotalPoints)
            .Take(limit)
            .ToListAsync(cancellationToken);

        if (scores.Count == 0)
            return [];

        var userIds = scores.Select(s => s.UserId).ToList();
        var users = await _dbContext.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .Select(u => new { u.Id, u.FullName, u.AvatarUrl })
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        return scores
            .Select((s, index) =>
            {
                users.TryGetValue(s.UserId, out var user);
                return new ReputationLeaderboardEntryDto
                {
                    Rank = index + 1,
                    UserId = s.UserId,
                    FullName = user?.FullName ?? "Community Member",
                    AvatarUrl = user?.AvatarUrl,
                    TotalPoints = s.TotalPoints
                };
            })
            .ToList();
    }

    private async Task EvaluateBadgesAsync(Guid userId, CancellationToken cancellationToken)
    {
        var total = await _dbContext.ReputationTransactions
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .SumAsync(r => (int?)r.Points, cancellationToken) ?? 0;

        var existingBadgeTypes = await _dbContext.Badges
            .AsNoTracking()
            .Where(b => b.UserId == userId)
            .Select(b => b.Type)
            .ToListAsync(cancellationToken);

        var awardedAny = false;
        foreach (var (threshold, badgeType, label) in BadgeMilestones)
        {
            if (total >= threshold && !existingBadgeTypes.Contains(badgeType))
            {
                await _dbContext.Badges.AddAsync(new Badge(userId, badgeType, label), cancellationToken);
                awardedAny = true;
                _logger.LogInformation("Awarded badge {BadgeType} to user {UserId} at {Points} reputation points",
                    badgeType, userId, total);
            }
        }

        if (awardedAny)
            await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
