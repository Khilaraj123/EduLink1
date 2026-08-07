using EduLink.Domain.Learning.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Courses
{
    internal sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Courses");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                .ValueGeneratedNever();

            builder.Property(c => c.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.Slug)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasIndex(c => c.Slug)
                .IsUnique()
                .HasFilter("\"IsDeleted\" = false");

            builder.Property(c => c.Description)
                .IsRequired()
                .HasMaxLength(4000);

            builder.Property(c => c.ThumbnailUrl)
                .HasMaxLength(500);

            builder.OwnsOne(c => c.Price, priceBuilder =>
            {
                priceBuilder.Property(p => p.Amount)
                    .HasColumnName("Price")
                    .HasPrecision(18, 2)
                    .IsRequired();

                priceBuilder.Property(p => p.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(3)
                    .IsRequired();
            });

            builder.Property(c => c.Level)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(c => c.Language)
                .IsRequired()
                .HasMaxLength(10)
                .HasDefaultValue("en");

            builder.Property(c => c.Status)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(c => c.InstructorId)
                .IsRequired();

            builder.Property(c => c.IsPublished)
                .IsRequired()
                .HasDefaultValue(false);

            // Soft delete query filter
            builder.HasQueryFilter(c => !c.IsDeleted);

            builder.Property(c => c.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(c => c.DeletedAt)
                .IsRequired(false);

            builder.Property(c => c.CreatedAt)
                .IsRequired();


            // Relationships
            builder.HasMany(c => c.Sections)
                .WithOne()
                .HasForeignKey("CourseId")
                .OnDelete(DeleteBehavior.Cascade);
            builder.Navigation(c => c.Sections)
                .HasField("_sections")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasMany(c => c.Reviews)
                .WithOne()
                .HasForeignKey("CourseId")
                .OnDelete(DeleteBehavior.Cascade);
            builder.Navigation(c => c.Reviews)
                .HasField("_reviews")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            // Indexes for performance
            builder.HasIndex(c => c.InstructorId);
            builder.HasIndex(c => c.Status);
            builder.HasIndex(c => new { c.Status, c.IsPublished });
            builder.HasIndex(c => c.CreatedAt);
        }
    }
}