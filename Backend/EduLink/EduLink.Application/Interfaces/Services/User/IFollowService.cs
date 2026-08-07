namespace EduLink.Application.Interfaces.Services.User;

public interface IFollowService
{
    Task FollowAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken = default);

    Task UnfollowAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken = default);

    Task<bool> IsFollowingAsync(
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
}