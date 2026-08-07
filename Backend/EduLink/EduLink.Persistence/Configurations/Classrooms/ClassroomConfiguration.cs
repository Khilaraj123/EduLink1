using EduLink.Domain.Classrooms.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Classrooms
{
    internal sealed class ClassroomConfiguration : IEntityTypeConfiguration<Classroom>
    {
        public void Configure(EntityTypeBuilder<Classroom> builder)
        {
            builder.ToTable("Classrooms");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .HasMaxLength(2000);

            builder.Property(x => x.InviteCode)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(x => x.InviteCode)
                .IsUnique()
                .HasFilter("\"IsDeleted\" = false");

            builder.Property(x => x.InstructorId)
                .IsRequired();

            builder.Property(x => x.CourseId);

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasMany(x => x.LiveSessions)
                .WithOne()
                .HasForeignKey(x => x.ClassroomId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.LiveSessions)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            // SoftDeleteEntity properties
            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false);

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}