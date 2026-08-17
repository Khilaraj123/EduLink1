using EduLink.Application.Common.Models;
using EduLink.Application.DTOs.User;

namespace EduLink.Application.Interfaces.Services.User;

public interface IUserService
{
    Task<UserDto> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<UserDto> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<UserDto> UpdateProfileAsync(
        Guid userId,
        UpdateUserDto request,
        CancellationToken cancellationToken = default);

    Task VerifyAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task ActivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<UserActivityDto> GetUserActivityAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<UserStatisticsDto> GetUserStatisticsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<PlatformStatisticsDto> GetPlatformStatisticsAsync(
        CancellationToken cancellationToken = default);

    Task<PaginatedList<UserDto>> SearchAsync(
        string query,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<PaginatedList<UserDto>> GetAllPagedAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<UserDto>> GetInstructorsAsync(
        CancellationToken cancellationToken = default);
}