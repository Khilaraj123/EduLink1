using EduLink.Domain.Common;

namespace EduLink.Domain.Payments.Aggregates;

public class Coupon : BaseEntity
{
    private Coupon() { }

    public Coupon(
        string code,
        decimal discountPercent,
        int maxUses,
        DateTime expiresAt,
        Guid? courseId = null)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("Coupon code is required.");
        if (discountPercent is <= 0 or > 100)
            throw new DomainException("Discount percent must be between 1 and 100.");
        if (maxUses < 1)
            throw new DomainException("Max uses must be at least 1.");

        Code = code.Trim().ToUpperInvariant();
        DiscountPercent = discountPercent;
        MaxUses = maxUses;
        ExpiresAt = expiresAt;
        CourseId = courseId;
    }

    public string Code { get; private set; } = default!;
    public decimal DiscountPercent { get; private set; }
    public int MaxUses { get; private set; }
    public int UsedCount { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public Guid? CourseId { get; private set; }

    public bool IsValid(DateTime nowUtc, Guid? courseId = null)
    {
        if (nowUtc > ExpiresAt) return false;
        if (UsedCount >= MaxUses) return false;
        if (CourseId.HasValue && courseId.HasValue && CourseId.Value != courseId.Value) return false;
        return true;
    }

    public decimal ApplyDiscount(decimal originalPrice, DateTime nowUtc, Guid? courseId = null)
    {
        if (originalPrice < 0)
            throw new DomainException("Original price cannot be negative.");
        if (!IsValid(nowUtc, courseId))
            throw new DomainException("Coupon is expired, exhausted, or not valid for this course.");

        var discount = Math.Round(originalPrice * (DiscountPercent / 100m), 2);
        return Math.Max(0m, originalPrice - discount);
    }

    public void Redeem()
    {
        if (UsedCount >= MaxUses)
            throw new DomainException("Coupon usage limit reached.");
        UsedCount++;
    }
}

public class WishlistItem : BaseEntity
{
    private WishlistItem() { }

    public WishlistItem(Guid userId, Guid courseId)
    {
        if (userId == Guid.Empty || courseId == Guid.Empty)
            throw new DomainException("User and course are required.");
        UserId = userId;
        CourseId = courseId;
        AddedAt = DateTime.UtcNow;
    }

    public Guid UserId { get; private set; }
    public Guid CourseId { get; private set; }
    public DateTime AddedAt { get; private set; }
}

public class LearningPath : SoftDeleteEntity
{
    private readonly List<LearningPathCourse> _courses = new();

    private LearningPath() { }

    public LearningPath(string title, string description, Guid createdById)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Learning path title is required.");
        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        CreatedById = createdById;
    }

    public string Title { get; private set; } = default!;
    public string Description { get; private set; } = string.Empty;
    public Guid CreatedById { get; private set; }
    public IReadOnlyCollection<LearningPathCourse> Courses => _courses.AsReadOnly();

    public void AddCourse(Guid courseId, int orderIndex)
    {
        if (_courses.Any(c => c.CourseId == courseId))
            throw new DomainException("Course is already in this learning path.");
        _courses.Add(new LearningPathCourse(Id, courseId, orderIndex));
    }
}

public class LearningPathCourse : BaseEntity
{
    private LearningPathCourse() { }

    internal LearningPathCourse(Guid learningPathId, Guid courseId, int orderIndex)
    {
        LearningPathId = learningPathId;
        CourseId = courseId;
        OrderIndex = orderIndex;
    }

    public Guid LearningPathId { get; private set; }
    public Guid CourseId { get; private set; }
    public int OrderIndex { get; private set; }
}

public class InstructorPayout : BaseEntity
{
    private InstructorPayout() { }

    public InstructorPayout(Guid instructorId, decimal grossAmount, decimal platformFeePercent = 15m)
    {
        if (instructorId == Guid.Empty)
            throw new DomainException("Instructor is required.");
        if (grossAmount < 0)
            throw new DomainException("Gross amount cannot be negative.");
        if (platformFeePercent is < 0 or > 100)
            throw new DomainException("Platform fee percent must be between 0 and 100.");

        InstructorId = instructorId;
        GrossAmount = grossAmount;
        PlatformFee = Math.Round(grossAmount * (platformFeePercent / 100m), 2);
        NetAmount = grossAmount - PlatformFee;
        Status = "Pending";
        CreatedAt = DateTime.UtcNow;
    }

    public Guid InstructorId { get; private set; }
    public decimal GrossAmount { get; private set; }
    public decimal PlatformFee { get; private set; }
    public decimal NetAmount { get; private set; }
    public string Status { get; private set; } = "Pending";
    public DateTime CreatedAt { get; private set; }

    public void MarkPaid()
    {
        Status = "Paid";
    }
}
