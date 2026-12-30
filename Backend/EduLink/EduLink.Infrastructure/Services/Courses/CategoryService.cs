using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Course;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Course;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Common;
using EduLink.Domain.Learning.Aggregates;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Courses;

public sealed class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper,
        ILogger<CategoryService> logger)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CategoryDto> GetByIdAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken)
            ?? throw new NotFoundException($"Category {categoryId} not found.");

        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<IReadOnlyCollection<CategoryDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyCollection<CategoryDto>>(categories);
    }

    public async Task<IReadOnlyCollection<CategoryDto>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetActiveAsync(cancellationToken);
        return _mapper.Map<IReadOnlyCollection<CategoryDto>>(categories);
    }

    public async Task<CategoryDto> CreateAsync(
        CreateCategoryDto request,
        CancellationToken cancellationToken = default)
    {
        // Check if category with same name already exists
        var existingCategory = await _categoryRepository.GetByNameAsync(
            request.Name,
            cancellationToken);

        if (existingCategory is not null)
        {
            _logger.LogWarning("Category creation failed: name '{Name}' already exists", request.Name);
            throw new DomainException($"A category with name '{request.Name}' already exists.");
        }

        var currentUserId = _currentUserService.IsAuthenticated()
            ? _currentUserService.GetUserId()
            : (Guid?)null;

        var category = new Category(request.Name, request.Description, currentUserId);

        await _categoryRepository.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Category '{Name}' created with ID {CategoryId}",
            request.Name, category.Id);

        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> UpdateAsync(
        Guid categoryId,
        UpdateCategoryDto request,
        CancellationToken cancellationToken = default)
    {
        var category = await GetCategoryOrThrowAsync(categoryId, cancellationToken);

        var isAdmin = _currentUserService.IsInRole("Admin");
        var currentUserId = _currentUserService.IsAuthenticated()
            ? _currentUserService.GetUserId()
            : (Guid?)null;

        if (!isAdmin && (category.CreatedBy is null || category.CreatedBy != currentUserId))
        {
            _logger.LogWarning("Category {CategoryId} update denied for user {UserId}",
                categoryId, currentUserId);
            throw new ForbiddenAccessException("You can only edit categories that you created.");
        }

        // Check if another category with same name exists
        var existingCategory = await _categoryRepository.GetByNameAsync(
            request.Name,
            cancellationToken);

        if (existingCategory is not null && existingCategory.Id != categoryId)
        {
            _logger.LogWarning("Category {CategoryId} update failed: name '{Name}' already exists",
                categoryId, request.Name);
            throw new DomainException($"A category with name '{request.Name}' already exists.");
        }

        category.UpdateDetails(request.Name, request.Description, currentUserId);

        _categoryRepository.Update(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Category {CategoryId} updated", categoryId);

        return _mapper.Map<CategoryDto>(category);
    }

    public async Task ActivateAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        var category = await GetCategoryOrThrowAsync(categoryId, cancellationToken);

        category.Activate();

        _categoryRepository.Update(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Category {CategoryId} activated", categoryId);
    }

    public async Task DeactivateAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        var category = await GetCategoryOrThrowAsync(categoryId, cancellationToken);

        category.Deactivate();

        _categoryRepository.Update(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Category {CategoryId} deactivated", categoryId);
    }

    public async Task DeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        var category = await GetCategoryOrThrowAsync(categoryId, cancellationToken);

        _categoryRepository.Remove(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Category {CategoryId} deleted", categoryId);
    }


    // Private Helpers


    private async Task<Category> GetCategoryOrThrowAsync(
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        return await _categoryRepository.GetByIdAsync(categoryId, cancellationToken)
            ?? throw new NotFoundException($"Category {categoryId} not found.");
    }
}