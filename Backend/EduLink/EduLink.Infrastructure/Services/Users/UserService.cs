using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.Common.Models;
using EduLink.Application.DTOs.User;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Common;
using EduLink.Domain.Community.Aggregates;
using EduLink.Domain.Identity.Aggregates;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Users;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ICertificateRepository _certificateRepository;
    private readonly IQuestionRepository _questionRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IFollowService _followService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepository, IEnrollmentRepository enrollmentRepository, ICertificateRepository certificateRepository, IQuestionRepository questionRepository, ICourseRepository courseRepository, IFollowService followService, IUnitOfWork unitOfWork, UserManager<User> userManager, ICurrentUserService currentUserService, IMapper mapper, ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _enrollmentRepository = enrollmentRepository;
        _certificateRepository = certificateRepository;
        _questionRepository = questionRepository;
        _courseRepository = courseRepository;
        _followService = followService;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _currentUserService = currentUserService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<UserDto> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException($"User {userId} not found.");

        return await MapUserToDtoWithRoleAsync(user);
    }

    public async Task<UserDto> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email is required.");

        var user = await _userRepository.GetByEmailAsync(email, cancellationToken)
            ?? throw new NotFoundException($"User with email '{email}' not found.");

        return await MapUserToDtoWithRoleAsync(user);
    }

    public async Task<UserDto> UpdateProfileAsync(
        Guid userId,
        UpdateUserDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(userId, cancellationToken);

        AssertUserCanModify(userId);

        user.UpdateProfile(
            fullName: request.FullName,
            bio: request.Bio,
            avatarUrl: request.AvatarUrl);

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await MapUserToDtoWithRoleAsync(user);
    }

    public async Task VerifyAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(userId, cancellationToken);

        user.Verify();

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ActivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(userId, cancellationToken);

        // Only admins or the user themselves can activate
        AssertAdminOrSelf(userId);

        user.Activate();

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(userId, cancellationToken);

        // Only the user themselves can deactivate their account
        AssertUserCanModify(userId);

        user.Deactivate();

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(userId, cancellationToken);

        // Only the user themselves or admins can delete
        AssertAdminOrSelf(userId);

        user.Delete();

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<UserActivityDto> GetUserActivityAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(userId, cancellationToken);

        var enrollments = await _enrollmentRepository.GetByStudentIdAsync(userId, cancellationToken);
        var certificates = await _certificateRepository.GetByUserIdAsync(userId, cancellationToken);
        var questions = await _questionRepository.GetByAuthorIdAsync(userId, cancellationToken);
        var courses = await _courseRepository.GetInstructorCoursesAsync(userId, cancellationToken);
        var followerCount = await _followService.GetFollowerCountAsync(userId, cancellationToken);
        var followingCount = await _followService.GetFollowingCountAsync(userId, cancellationToken);

        _logger.LogInformation("Retrieved activity for user {UserId}", userId);

        return new UserActivityDto
        {
            UserId = userId,
            FullName = user.FullName,
            CourseEnrollments = enrollments.Count,
            CertificatesEarned = certificates.Count,
            QuestionsAsked = questions.Count,
            CoursesCreated = courses.Count,
            JoinedDate = user.CreatedAt,
            LastActive = DateTime.UtcNow,
            FollowerCount = followerCount,
            FollowingCount = followingCount
        };
    }

    public async Task<UserStatisticsDto> GetUserStatisticsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(userId, cancellationToken);

        var enrollments = await _enrollmentRepository.GetByStudentIdAsync(userId, cancellationToken);
        var completedEnrollments = enrollments.Count(e => e.IsCompleted);
        var certificates = await _certificateRepository.GetByUserIdAsync(userId, cancellationToken);
        var averageProgress = enrollments.Any() ? enrollments.Average(e => e.ProgressPercent) : 0;

        var questions = await _questionRepository.GetByAuthorIdAsync(userId, cancellationToken);
        var courses = await _courseRepository.GetInstructorCoursesAsync(userId, cancellationToken);

        var totalStudents = 0;

        foreach (var course in courses)
        {
            var courseEnrollments = await _enrollmentRepository.GetByCourseIdAsync(
                course.Id,
                cancellationToken);
            totalStudents += courseEnrollments.Count;
        }

        _logger.LogInformation("Retrieved statistics for user {UserId}", userId);

        return new UserStatisticsDto
        {
            UserId = userId,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            TotalEnrollments = enrollments.Count,
            CompletedCourses = completedEnrollments,
            AverageProgress = Math.Round((decimal)averageProgress, 2),
            TotalCertificates = certificates.Count,
            CommunityContributions = questions.Count,
            CoursesCreated = courses.Count,
            TotalStudents = totalStudents,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<PlatformStatisticsDto> GetPlatformStatisticsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var allUsers = await _userRepository.GetAllAsync(cancellationToken);
            var activeUsers = allUsers.Count(u => u.IsActive);
            var inactiveUsers = allUsers.Count(u => !u.IsActive);
            var verifiedUsers = allUsers.Count(u => u.IsVerified);

            var studentRole = await _userManager.GetUsersInRoleAsync("Student");
            var instructorRole = await _userManager.GetUsersInRoleAsync("Instructor");
            var adminRole = await _userManager.GetUsersInRoleAsync("Admin");

            var allCourses = await _courseRepository.GetAllAsync(cancellationToken);
            var publishedCourses = allCourses.Count(c =>
                c.Status == Domain.SharedKernel.Enums.CourseStatus.Published);

            var totalEnrollments = 0;
            var completedEnrollments = 0;

            foreach (var course in allCourses)
            {
                var enrollments = await _enrollmentRepository.GetByCourseIdAsync(
                    course.Id,
                    cancellationToken);
                totalEnrollments += enrollments.Count;
                completedEnrollments += enrollments.Count(e => e.IsCompleted);
            }

            return new PlatformStatisticsDto
            {
                TotalUsers = allUsers.Count,
                ActiveUsers = activeUsers,
                InactiveUsers = inactiveUsers,
                VerifiedUsers = verifiedUsers,
                StudentCount = studentRole.Count,
                InstructorCount = instructorRole.Count,
                AdminCount = adminRole.Count,
                TotalCourses = allCourses.Count,
                PublishedCourses = publishedCourses,
                TotalEnrollments = totalEnrollments,
                CompletedEnrollments = completedEnrollments
            };
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Failed to get platform statistics");
            throw;
        }
    }

    public async Task<PaginatedList<UserDto>> SearchAsync(string query, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new DomainException("Search query is required.");

        if (page < 1 || pageSize < 1 || pageSize > 100)
            throw new DomainException("Invalid pagination parameters.");

        try
        {
            var (items, totalCount) = await _userRepository.SearchPagedAsync(query, page, pageSize, cancellationToken);
            
            var userDtos = await MapUsersToDtosWithRoleAsync(items);

            _logger.LogInformation("Searched users with query '{Query}', found {Count} results",
                query, totalCount);

            return PaginatedList<UserDto>.Create(userDtos, totalCount, page, pageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search users with query '{Query}'", query);
            throw;
        }
    }

    public async Task<PaginatedList<UserDto>> GetAllPagedAsync(int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
            throw new DomainException("Invalid pagination parameters.");

        var (items, totalCount) = await _userRepository.GetPagedAsync(page, pageSize, cancellationToken);

        var userDtos = await MapUsersToDtosWithRoleAsync(items);

        return PaginatedList<UserDto>.Create(userDtos, totalCount, page, pageSize);
    }

    public async Task<IReadOnlyCollection<UserDto>> GetInstructorsAsync(CancellationToken cancellationToken = default)
    {
        var instructors = await _userManager.GetUsersInRoleAsync("Instructor");
        var dtos = _mapper.Map<IReadOnlyCollection<UserDto>>(instructors);
        
        // Since they are all instructors, we can just assign the role directly
        return dtos.Select(d => d with { Role = "Instructor" }).ToList();
    }

    // ----------------------
    // Private Helpers
    // ----------------------

    private async Task<User> GetUserOrThrowAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException($"User {userId} not found.");
    }

    private void AssertUserCanModify(Guid userId)
    {
        var currentUserId = _currentUserService.GetUserId();

        if (userId != currentUserId)
            throw new DomainException("You can only modify your own profile.");
    }

    private void AssertAdminOrSelf(Guid userId)
    {
        var currentUserId = _currentUserService.GetUserId();
        var isAdmin = _currentUserService.IsInRole("Admin");

        if (userId != currentUserId && !isAdmin)
            throw new DomainException("You do not have permission to perform this action.");
    }

    private async Task<UserDto> MapUserToDtoWithRoleAsync(User user)
    {
        var userDto = _mapper.Map<UserDto>(user);
        var roles = await _userManager.GetRolesAsync(user);
        return userDto with { Role = roles.FirstOrDefault() ?? "Student" };
    }

    private async Task<IReadOnlyCollection<UserDto>> MapUsersToDtosWithRoleAsync(IEnumerable<User> users)
    {
        var dtos = new List<UserDto>();
        foreach (var user in users)
        {
            dtos.Add(await MapUserToDtoWithRoleAsync(user));
        }
        return dtos;
    }
}