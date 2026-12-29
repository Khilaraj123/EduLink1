using EduLink.Application.DTOs.Certificate;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Certificate;
using EduLink.Domain.Certificates.Aggregates;
using EduLink.Domain.SharedKernel.Enums;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Certificates;

public class BadgeService : IBadgeService
{
    private readonly IBadgeRepository _badgeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<BadgeService> _logger;

    public BadgeService(IBadgeRepository badgeRepository, IUnitOfWork unitOfWork, ILogger<BadgeService> logger)
    {
        _badgeRepository = badgeRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public Task<IReadOnlyCollection<BadgeDefinitionDto>> GetAllBadgeDefinitionsAsync(CancellationToken cancellationToken = default)
    {
        // In a real application, these might be stored in the database.
        // For now, we map the BadgeType enum to a static list.
        var definitions = new List<BadgeDefinitionDto>
        {
            new BadgeDefinitionDto
            {
                Id = Guid.NewGuid(),
                Type = BadgeType.CourseCompletion.ToString(),
                Name = "Course Completion",
                Description = "Awarded for completing a course."
            },
            new BadgeDefinitionDto
            {
                Id = Guid.NewGuid(),
                Type = BadgeType.TopPerformer.ToString(),
                Name = "Top Performer",
                Description = "Awarded for achieving high scores."
            },
            new BadgeDefinitionDto
            {
                Id = Guid.NewGuid(),
                Type = BadgeType.HelpfulStudent.ToString(),
                Name = "Helpful Student",
                Description = "Awarded for answering community questions."
            },
            new BadgeDefinitionDto
            {
                Id = Guid.NewGuid(),
                Type = BadgeType.EarlyAdopter.ToString(),
                Name = "Early Adopter",
                Description = "Awarded to the first users of the platform."
            },
            new BadgeDefinitionDto
            {
                Id = Guid.NewGuid(),
                Type = BadgeType.CommunityContributor.ToString(),
                Name = "Community Contributor",
                Description = "Awarded for active community participation."
            }
        };

        return Task.FromResult<IReadOnlyCollection<BadgeDefinitionDto>>(definitions);
    }

    public async Task<IReadOnlyCollection<BadgeDto>> GetUserBadgesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var badges = await _badgeRepository.GetByUserIdAsync(userId, cancellationToken);

        return badges.Select(b => new BadgeDto
        {
            Id = b.Id,
            UserId = b.UserId,
            Type = b.Type.ToString(),
            Label = b.Label,
            CourseId = b.CourseId,
            AwardedAt = b.AwardedAt
        }).ToList();
    }

    public async Task<BadgeDto> AwardBadgeAsync(Guid userId, BadgeType type, string label, Guid? courseId = null, CancellationToken cancellationToken = default)
    {
        var badge = new Badge(userId, type, label, courseId);

        await _badgeRepository.AddAsync(badge, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Badge {BadgeId} ({BadgeType}: '{Label}') awarded to user {UserId} (course {CourseId})",
            badge.Id, badge.Type, badge.Label, badge.UserId, badge.CourseId);

        return new BadgeDto
        {
            Id = badge.Id,
            UserId = badge.UserId,
            Type = badge.Type.ToString(),
            Label = badge.Label,
            CourseId = badge.CourseId,
            AwardedAt = badge.AwardedAt
        };
    }
}
