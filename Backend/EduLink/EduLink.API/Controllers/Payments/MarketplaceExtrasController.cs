using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Payments.Aggregates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.API.Controllers.Payments;

[Route("api/marketplace")]
[ApiController]
[Authorize]
public class MarketplaceExtrasController : ControllerBase
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public MarketplaceExtrasController(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    [HttpPost("coupons")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> CreateCoupon([FromBody] CreateCouponRequest request, CancellationToken cancellationToken)
    {
        var coupon = new Coupon(request.Code, request.DiscountPercent, request.MaxUses, request.ExpiresAt, request.CourseId);
        await _dbContext.Coupons.AddAsync(coupon, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(coupon);
    }

    [HttpPost("coupons/validate")]
    public async Task<IActionResult> ValidateCoupon([FromBody] ValidateCouponRequest request, CancellationToken cancellationToken)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        var coupon = await _dbContext.Coupons.FirstOrDefaultAsync(c => c.Code == code, cancellationToken);
        if (coupon is null)
            return NotFound(new { message = "Coupon not found." });

        var discountedPrice = coupon.ApplyDiscount(request.OriginalPrice, DateTime.UtcNow, request.CourseId);
        return Ok(new { coupon.Code, coupon.DiscountPercent, request.OriginalPrice, discountedPrice });
    }

    [HttpGet("wishlist")]
    public async Task<IActionResult> GetWishlist(CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var items = await _dbContext.WishlistItems
            .AsNoTracking()
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.AddedAt)
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost("wishlist/{courseId:guid}/toggle")]
    public async Task<IActionResult> ToggleWishlist(Guid courseId, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var existing = await _dbContext.WishlistItems
            .FirstOrDefaultAsync(w => w.UserId == userId && w.CourseId == courseId, cancellationToken);

        if (existing is not null)
        {
            _dbContext.WishlistItems.Remove(existing);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Ok(new { wishlisted = false });
        }

        await _dbContext.WishlistItems.AddAsync(new WishlistItem(userId, courseId), cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new { wishlisted = true });
    }

    [HttpGet("learning-paths")]
    [AllowAnonymous]
    public async Task<IActionResult> GetLearningPaths(CancellationToken cancellationToken)
    {
        var paths = await _dbContext.LearningPaths
            .AsNoTracking()
            .Include(p => p.Courses.OrderBy(c => c.OrderIndex))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
        return Ok(paths);
    }

    [HttpPost("learning-paths")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> CreateLearningPath([FromBody] CreateLearningPathRequest request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var path = new LearningPath(request.Title, request.Description, userId);
        for (var i = 0; i < request.CourseIds.Count; i++)
        {
            path.AddCourse(request.CourseIds[i], i);
        }
        await _dbContext.LearningPaths.AddAsync(path, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(path);
    }

    [HttpGet("earnings")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> GetEarnings(CancellationToken cancellationToken)
    {
        var instructorId = _currentUserService.GetUserId();
        var payouts = await _dbContext.InstructorPayouts
            .AsNoTracking()
            .Where(p => p.InstructorId == instructorId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            instructorId,
            totalGross = payouts.Sum(p => p.GrossAmount),
            totalFees = payouts.Sum(p => p.PlatformFee),
            totalNet = payouts.Sum(p => p.NetAmount),
            payouts
        });
    }

    public sealed record CreateCouponRequest(string Code, decimal DiscountPercent, int MaxUses, DateTime ExpiresAt, Guid? CourseId);
    public sealed record ValidateCouponRequest(string Code, decimal OriginalPrice, Guid? CourseId);
    public sealed record CreateLearningPathRequest(string Title, string Description, List<Guid> CourseIds);
}
