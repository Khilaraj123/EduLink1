using EduLink.Domain.Payments.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Payments;

internal sealed class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("Coupons");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
        builder.Property(x => x.DiscountPercent).HasPrecision(5, 2);
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

internal sealed class WishlistItemConfiguration : IEntityTypeConfiguration<WishlistItem>
{
    public void Configure(EntityTypeBuilder<WishlistItem> builder)
    {
        builder.ToTable("WishlistItems");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => new { x.UserId, x.CourseId }).IsUnique();
    }
}

internal sealed class LearningPathConfiguration : IEntityTypeConfiguration<LearningPath>
{
    public void Configure(EntityTypeBuilder<LearningPath> builder)
    {
        builder.ToTable("LearningPaths");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.HasQueryFilter(x => !x.IsDeleted);

        builder.HasMany(x => x.Courses)
            .WithOne()
            .HasForeignKey(c => c.LearningPathId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class LearningPathCourseConfiguration : IEntityTypeConfiguration<LearningPathCourse>
{
    public void Configure(EntityTypeBuilder<LearningPathCourse> builder)
    {
        builder.ToTable("LearningPathCourses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => new { x.LearningPathId, x.CourseId }).IsUnique();
    }
}

internal sealed class InstructorPayoutConfiguration : IEntityTypeConfiguration<InstructorPayout>
{
    public void Configure(EntityTypeBuilder<InstructorPayout> builder)
    {
        builder.ToTable("InstructorPayouts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.GrossAmount).HasPrecision(12, 2);
        builder.Property(x => x.PlatformFee).HasPrecision(12, 2);
        builder.Property(x => x.NetAmount).HasPrecision(12, 2);
        builder.Property(x => x.Status).IsRequired().HasMaxLength(30);
        builder.HasIndex(x => x.InstructorId);
    }
}
