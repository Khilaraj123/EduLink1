using EduLink.Domain.Assessments.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Assignments
{
    internal sealed class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
    {
        public void Configure(EntityTypeBuilder<Assignment> builder)
        {
            builder.ToTable("Assignments");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .HasMaxLength(4000);

            builder.Property(x => x.DueDate)
                .IsRequired();

            builder.Property(x => x.MaxScore)
                .HasPrecision(5, 2)
                .HasDefaultValue(100);

            builder.Property(x => x.AllowLate)
                .HasDefaultValue(false);

            builder.Property(x => x.AllowResubmission)
                .HasDefaultValue(false);

            builder.Property(x => x.MaxAttempts)
                .HasDefaultValue(1);

            builder.HasMany(x => x.Submissions)
                .WithOne(x => x.Assignment)
                .HasForeignKey(x => x.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.RubricCriteria)
                .WithOne()
                .HasForeignKey(x => x.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
