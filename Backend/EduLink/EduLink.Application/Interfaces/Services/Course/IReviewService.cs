using EduLink.Application.DTOs.Course;

namespace EduLink.Application.Interfaces.Services.Course;

public interface IReviewService
{
    Task<ReviewDto> GetByIdAsync(
        Guid reviewId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ReviewDto>> GetByCourseIdAsync(
        Guid courseId,
        CancellationToken cancellationToken = default);

    Task<ReviewDto> CreateAsync(
        CreateReviewDto request,
        CancellationToken cancellationToken = default);

    Task<ReviewDto> UpdateAsync(
        Guid reviewId,
        UpdateReviewDto request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid reviewId,
        CancellationToken cancellationToken = default);
}