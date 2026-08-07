using EduLink.Application.DTOs.Course;

namespace EduLink.Application.Interfaces.Services.Course
{
    public interface ICategoryService
    {
        Task<CategoryDto> GetByIdAsync(
            Guid categoryId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<CategoryDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<CategoryDto>> GetActiveAsync(
            CancellationToken cancellationToken = default);

        Task<CategoryDto> CreateAsync(
        CreateCategoryDto request,
        CancellationToken cancellationToken = default);

        Task<CategoryDto> UpdateAsync(
            Guid categoryId,
            UpdateCategoryDto request,
            CancellationToken cancellationToken = default);

        Task ActivateAsync(
            Guid categoryId,
            CancellationToken cancellationToken = default);

        Task DeactivateAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default);

        Task DeleteAsync(
            Guid categoryId,
            CancellationToken cancellationToken = default);
    }
}
