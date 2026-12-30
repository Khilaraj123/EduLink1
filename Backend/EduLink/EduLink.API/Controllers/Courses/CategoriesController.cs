using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Course;
using EduLink.Application.Interfaces.Services.Course;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Courses;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ILogger<CategoriesController> _logger;
    private readonly ICategoryService _categoryService;

    public CategoriesController(ILogger<CategoriesController> logger, ICategoryService categoryService)
    {
        _logger = logger;
        _categoryService = categoryService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyCollection<CategoryDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var categories = await _categoryService.GetAllAsync(cancellationToken);
            return Ok(categories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get categories");
            return StatusCode(500, new { message = "Failed to retrieve categories" });
        }
    }

    [HttpGet("active")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyCollection<CategoryDto>>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var categories = await _categoryService.GetActiveAsync(cancellationToken);
            return Ok(categories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get active categories");
            return StatusCode(500, new { message = "Failed to retrieve categories" });
        }
    }

    [HttpGet("{categoryId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<CategoryDto>> GetByIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        try
        {
           var category = await _categoryService.GetByIdAsync(categoryId, cancellationToken);
            return Ok(category);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get category {CategoryId}", categoryId);
            return NotFound(new { message = "Category not found" });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<CategoryDto>> CreateAsync(CreateCategoryDto request, CancellationToken cancellationToken = default)
    {
        try
        {
            var category = await _categoryService.CreateAsync(request, cancellationToken);

            _logger.LogInformation("Category '{Name}' created", request.Name);

            return Ok(category);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create category");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("update/{categoryId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<CategoryDto>> UpdateAsync(
        Guid categoryId,
        UpdateCategoryDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var category = await _categoryService.UpdateAsync(categoryId, request, cancellationToken);

            _logger.LogInformation("Category {CategoryId} updated", categoryId);

            return Ok(category);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Category {CategoryId} not found for update", categoryId);
            return NotFound(new { message = ex.Message });
        }
        catch (ForbiddenAccessException ex)
        {
            _logger.LogWarning(ex, "Forbidden update attempt on category {CategoryId}", categoryId);
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to update category {CategoryId}", categoryId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{categoryId:guid}/activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ActivateAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        try
        {
            await _categoryService.ActivateAsync(categoryId, cancellationToken);

            _logger.LogInformation("Category {categoryId} activated", categoryId);
            return Ok(new { message = "Category activated successfully" });
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex, "Failed to activate category {categoryId}", categoryId);
            return BadRequest(new {message = ex.Message});
        }
    }

    [HttpPost("{categoryId:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        try
        {
            await _categoryService.DeactivateAsync(categoryId, cancellationToken);

            _logger.LogInformation("Category {categoryId} deactivated", categoryId);
            return Ok(new { message = "Category deactivated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to deactivate category {CategoryId}", categoryId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{categoryId:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult > DeleteAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        try
        {
            await _categoryService.DeleteAsync(categoryId, cancellationToken);

            _logger.LogInformation("Category {CategoryId} deleted", categoryId);

            return Ok(new { message = "Category deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to delete category {CategoryId}", categoryId);
            return BadRequest(new { message = ex.Message });
        }
    }
}