using EduLink.Domain.Common;
using EduLink.Domain.Payments.Aggregates;

namespace EduLink.UnitTest.Domain.Payments;

public class MarketplaceExtrasTests
{
    [Fact]
    public void Coupon_ApplyDiscount_CalculatesDiscountedPrice()
    {
        var coupon = new Coupon("save20", 20m, 10, DateTime.UtcNow.AddDays(7));
        var discounted = coupon.ApplyDiscount(100m, DateTime.UtcNow);

        Assert.Equal("SAVE20", coupon.Code);
        Assert.Equal(80m, discounted);
    }

    [Fact]
    public void Coupon_Expired_ThrowsDomainException()
    {
        var coupon = new Coupon("OLD", 10m, 5, DateTime.UtcNow.AddDays(-1));
        Assert.Throws<DomainException>(() => coupon.ApplyDiscount(50m, DateTime.UtcNow));
    }

    [Fact]
    public void InstructorPayout_CalculatesPlatformFeeAndNet()
    {
        var payout = new InstructorPayout(Guid.NewGuid(), 200m, 15m);
        Assert.Equal(30m, payout.PlatformFee);
        Assert.Equal(170m, payout.NetAmount);
        Assert.Equal("Pending", payout.Status);

        payout.MarkPaid();
        Assert.Equal("Paid", payout.Status);
    }

    [Fact]
    public void LearningPath_RejectsDuplicateCourses()
    {
        var path = new LearningPath("Fullstack .NET", "Learn backend + React", Guid.NewGuid());
        var courseId = Guid.NewGuid();
        path.AddCourse(courseId, 0);

        Assert.Throws<DomainException>(() => path.AddCourse(courseId, 1));
    }
}
