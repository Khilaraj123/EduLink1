using EduLink.Domain.Identity.Aggregates;

namespace EduLink.Application.Interfaces.Persistence.Repositories;

public interface IFollowRepository : IBaseRepository<Follow>
{

    Task<bool> IsFollowingAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken = default);

 
    Task<Follow?> GetFollowAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Guid>> GetFollowersAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Guid>> GetFollowingAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<int> GetFollowerCountAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<int> GetFollowingCountAsync(
        Guid userId,
        CancellationToken cancellationToken = default);


    Task<IReadOnlyCollection<Guid>> GetFollowersAsync(
        Guid userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Guid>> GetFollowingAsync(
        Guid userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}