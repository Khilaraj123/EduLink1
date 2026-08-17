using EduLink.Application.DTOs.Certificate;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.Interfaces.Services.Certificate;

public interface IBadgeService
{
    Task<IReadOnlyCollection<BadgeDefinitionDto>> GetAllBadgeDefinitionsAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<BadgeDto>> GetUserBadgesAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<BadgeDto> AwardBadgeAsync(
        Guid userId,
        BadgeType type,
        string label,
        Guid? courseId = null,
        CancellationToken cancellationToken = default);
}
