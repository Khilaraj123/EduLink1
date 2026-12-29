using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Course;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Course;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Common;
using EduLink.Domain.Learning.Aggregates;
using EduLink.Domain.SharedKernel.ValueObjects;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Courses;

public sealed class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CourseService> _logger;

    public CourseService(
        ICourseRepository courseRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<CourseService> logger)
    {
        _courseRepository = courseRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<CourseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var courses = await _courseRepository.GetAllAsync(cancellationToken);

        if (courses == null)
            throw new NotFoundException("Courses not found");

        return _mapper.Map<IReadOnlyCollection<CourseDto>>(courses);
    }

    public async Task<CourseDetailDto> GetByIdAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetByIdAsync(courseId, cancellationToken)
            ?? throw new NotFoundException($"Course {courseId} not found.");

        return _mapper.Map<CourseDetailDto>(course);
    }

    public async Task<CourseDto> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(slug))
            throw new DomainException("Slug is required.");

        var course = await _courseRepository.GetBySlugAsync(slug, cancellationToken)
            ?? throw new NotFoundException($"Course with slug '{slug}' not found.");

        return _mapper.Map<CourseDto>(course);
    }

    public async Task<IReadOnlyCollection<CourseDto>> GetPublishedAsync(
        CancellationToken cancellationToken = default)
    {
        var courses = await _courseRepository.GetPublishedCoursesAsync(cancellationToken);

        return _mapper.Map<IReadOnlyCollection<CourseDto>>(courses);
    }

    public async Task<IReadOnlyCollection<CourseDto>> GetByInstructorAsync(
        Guid instructorId,
        CancellationToken cancellationToken = default)
    {
        var courses = await _courseRepository.GetInstructorCoursesAsync(
            instructorId,
            cancellationToken);

        return _mapper.Map<IReadOnlyCollection<CourseDto>>(courses);
    }

    public async Task<CourseDto> CreateAsync(
        CreateCourseDto request,
        CancellationToken cancellationToken = default)
    {
        var instructorId = _currentUserService.GetUserId();

        var slug = GenerateSlug(request.Title);

        // Check if slug already exists
        var existingCourse = await _courseRepository.GetBySlugAsync(slug, cancellationToken);
        if (existingCourse is not null)
        {
            _logger.LogWarning(
                "Course creation failed for instructor {InstructorId}: slug '{Slug}' already exists",
                instructorId, slug);
            throw new DomainException($"A course with slug '{slug}' already exists.");
        }

        var price = new Money(request.Price, string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency);

        var course = new Course(
            title: request.Title,
            slug: slug,
            description: request.Description,
            instructorId: instructorId,
            price: price,
            level: request.Level,
            isPublished: request.IsPublished,
            language: request.Language,
            thumbnailUrl: request.ThumbnailUrl);

        await _courseRepository.AddAsync(course, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Course '{Title}' created with ID {CourseId} (slug: '{Slug}') by instructor {InstructorId}",
            course.Title, course.Id, course.Slug, instructorId);

        return _mapper.Map<CourseDto>(course);
    }

    public async Task<CourseDto> UpdateAsync(
        Guid courseId,
        UpdateCourseDto request,
        CancellationToken cancellationToken = default)
    {
        var course = await GetCourseOrThrowAsync(courseId, cancellationToken);

        AssertInstructorOwnsCourse(course);

        var price = new Money(request.Price, string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency);

        course.UpdateDetails(
            title: request.Title,
            description: request.Description,
            level: request.Level,
            language: request.Language,
            thumbnailUrl: request.ThumbnailUrl);

        course.UpdatePrice(price);

        _courseRepository.Update(course);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Course {CourseId} updated by user {UserId}",
            courseId, _currentUserService.GetUserId());

        return _mapper.Map<CourseDto>(course);
    }

    public async Task PublishAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        var course = await GetCourseOrThrowAsync(courseId, cancellationToken);

        AssertInstructorOwnsCourse(course);

        course.Publish();

        _courseRepository.Update(course);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Course {CourseId} published by user {UserId}",
            courseId, _currentUserService.GetUserId());
    }

    public async Task ArchiveAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        var course = await GetCourseOrThrowAsync(courseId, cancellationToken);

        AssertInstructorOwnsCourse(course);

        course.Archive();

        _courseRepository.Update(course);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Course {CourseId} archived by user {UserId}",
            courseId, _currentUserService.GetUserId());
    }

    public async Task DeleteAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        var course = await GetCourseOrThrowAsync(courseId, cancellationToken);

        AssertInstructorOwnsCourse(course);

        course.IsDeleted = true;
        course.DeletedAt = DateTime.UtcNow;

        _courseRepository.Update(course);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Course {CourseId} soft-deleted by user {UserId}",
            courseId, _currentUserService.GetUserId());
    }

    // ----------------------
    // Private Helpers
    // ----------------------

    private async Task<Course> GetCourseOrThrowAsync(
        Guid courseId,
        CancellationToken cancellationToken)
    {
        return await _courseRepository.GetByIdAsync(courseId, cancellationToken)
            ?? throw new NotFoundException($"Course {courseId} not found.");
    }

    private void AssertInstructorOwnsCourse(Course course)
    {
        if (_currentUserService.IsInRole("Admin"))
            return;

        var currentUserId = _currentUserService.GetUserId();

        if (course.InstructorId != currentUserId)
        {
            _logger.LogWarning(
                "Unauthorized modification attempt on course {CourseId} by user {UserId} (owner: {OwnerId})",
                course.Id, currentUserId, course.InstructorId);
            throw new DomainException("You do not have permission to modify this course.");
        }
    }

    private static string GenerateSlug(string title)
    {
        return System.Text.RegularExpressions.Regex.Replace(
            title.ToLowerInvariant().Trim(),
            @"\s+", "-")
            .RegexReplace(@"[^a-z0-9\-]", "");
    }
}

public static class StringExtensions
{
    public static string RegexReplace(this string input, string pattern, string replacement)
    {
        return System.Text.RegularExpressions.Regex.Replace(input, pattern, replacement);
    }
}