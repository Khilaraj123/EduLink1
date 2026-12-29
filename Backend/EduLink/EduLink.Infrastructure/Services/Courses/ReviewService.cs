using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Course;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Course;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Common;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Courses;

public sealed class ReviewService : IReviewService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(
        ICourseRepository courseRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<ReviewService> logger)
    {
        _courseRepository = courseRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ReviewDto> GetByIdAsync(
        Guid reviewId,
        CancellationToken cancellationToken = default)
    {
        var course = await FindCourseByReviewIdAsync(reviewId, cancellationToken);

        var review = course.Reviews
            .FirstOrDefault(r => r.Id == reviewId)
            ?? throw new NotFoundException($"Review {reviewId} not found.");

        return _mapper.Map<ReviewDto>(review);
    }

    public async Task<IReadOnlyCollection<ReviewDto>> GetByCourseIdAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        var course = await GetCourseOrThrowAsync(courseId, cancellationToken);

        return _mapper.Map<IReadOnlyCollection<ReviewDto>>(course.Reviews);
    }

    public async Task<ReviewDto> CreateAsync(
        CreateReviewDto request,
        CancellationToken cancellationToken = default)
    {
        var userId = _currentUserService.GetUserId();

        var course = await GetCourseOrThrowAsync(request.CourseId, cancellationToken);

        var review = course.AddReview(
            userId: userId,
            rating: request.Rating,
            comment: request.Comment);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Review {ReviewId} (rating {Rating}) created for course {CourseId} by user {UserId}",
            review.Id, review.Rating, request.CourseId, userId);

        return _mapper.Map<ReviewDto>(review);
    }

    public async Task<ReviewDto> UpdateAsync(
        Guid reviewId,
        UpdateReviewDto request,
        CancellationToken cancellationToken = default)
    {
        var course = await FindCourseByReviewIdAsync(reviewId, cancellationToken);

        var review = course.Reviews
            .FirstOrDefault(r => r.Id == reviewId)
            ?? throw new NotFoundException($"Review {reviewId} not found.");

        AssertReviewerOwnsReview(review);

        review.Update(request.Rating, request.Comment);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Review {ReviewId} (rating {Rating}) in course {CourseId} updated by user {UserId}",
            reviewId, request.Rating, course.Id, _currentUserService.GetUserId());

        return _mapper.Map<ReviewDto>(review);
    }

    public async Task DeleteAsync(
        Guid reviewId,
        CancellationToken cancellationToken = default)
    {
        var course = await FindCourseByReviewIdAsync(reviewId, cancellationToken);

        var review = course.Reviews
            .FirstOrDefault(r => r.Id == reviewId)
            ?? throw new NotFoundException($"Review {reviewId} not found.");

        AssertReviewerOwnsReview(review);

        course.RemoveReview(reviewId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Review {ReviewId} in course {CourseId} deleted by user {UserId}",
            reviewId, course.Id, _currentUserService.GetUserId());
    }

    // ----------------------
    // Private Helpers
    // ----------------------

    private async Task<Domain.Learning.Aggregates.Course> GetCourseOrThrowAsync(
        Guid courseId,
        CancellationToken cancellationToken)
    {
        return await _courseRepository.GetByIdAsync(courseId, cancellationToken)
            ?? throw new NotFoundException($"Course {courseId} not found.");
    }

    private async Task<Domain.Learning.Aggregates.Course> FindCourseByReviewIdAsync(
        Guid reviewId,
        CancellationToken cancellationToken)
    {
        return await _courseRepository.GetByReviewIdAsync(reviewId, cancellationToken)
            ?? throw new NotFoundException($"Review {reviewId} not found.");
    }

    private void AssertReviewerOwnsReview(Domain.Learning.Aggregates.Review review)
    {
        var currentUserId = _currentUserService.GetUserId();

        if (review.UserId != currentUserId)
        {
            _logger.LogWarning(
                "Unauthorized modification attempt on review {ReviewId} by user {UserId} (owner: {OwnerId})",
                review.Id, currentUserId, review.UserId);
            throw new DomainException("You can only modify your own review.");
        }
    }
}