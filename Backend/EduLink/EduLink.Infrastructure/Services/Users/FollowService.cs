using EduLink.Application.Common.Exceptions;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Common;
using EduLink.Domain.Identity.Aggregates;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Users;

public sealed class FollowService : IFollowService
{
    private readonly IFollowRepository _followRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<FollowService> _logger;

    public FollowService(IFollowRepository followRepository, IUserRepository userRepository, IUnitOfWork unitOfWork, ILogger<FollowService> logger)
    {
        _followRepository = followRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task FollowAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (followerId == followingId)
                throw new DomainException("You cannot follow yourself.");

            var follower = await _userRepository.GetByIdAsync(followerId, cancellationToken);
            if (follower == null)
                throw new NotFoundException($"User {followerId} not found.");

            var following = await _userRepository.GetByIdAsync(followingId, cancellationToken);
            if (following == null)
                throw new NotFoundException($"User {followingId} not found.");

            var isFollowing = await _followRepository.IsFollowingAsync(
                followerId,
                followingId,
                cancellationToken);

            if (isFollowing)
                throw new DomainException("You are already following this user.");

            var follow = new Follow(followerId, followingId);
            await _followRepository.AddAsync(follow, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {FollowerId} followed user {FollowingId}",
                followerId, followingId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to follow user {FollowingId}", followingId);
            throw;
        }
    }

    public async Task UnfollowAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (followerId == followingId)
                throw new DomainException("You cannot unfollow yourself.");

            var follow = await _followRepository.GetFollowAsync(
                followerId,
                followingId,
                cancellationToken)
                ?? throw new NotFoundException("Not following this user.");

            _followRepository.Remove(follow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {FollowerId} unfollowed user {FollowingId}",
                followerId, followingId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to unfollow user {FollowingId}", followingId);
            throw;
        }
    }

    public async Task<bool> IsFollowingAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _followRepository.IsFollowingAsync(
                followerId,
                followingId,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to check following status");
            throw;
        }
    }

    public async Task<IReadOnlyCollection<Guid>> GetFollowersAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _followRepository.GetFollowersAsync(userId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get followers for user {UserId}", userId);
            throw;
        }
    }

    public async Task<IReadOnlyCollection<Guid>> GetFollowingAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _followRepository.GetFollowingAsync(userId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get following for user {UserId}", userId);
            throw;
        }
    }

    public async Task<int> GetFollowerCountAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _followRepository.GetFollowerCountAsync(userId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get follower count for user {UserId}", userId);
            throw;
        }
    }

    public async Task<int> GetFollowingCountAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _followRepository.GetFollowingCountAsync(userId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get following count for user {UserId}", userId);
            throw;
        }
    }
}