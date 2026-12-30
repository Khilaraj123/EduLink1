using EduLink.Domain.Classrooms.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Classrooms;

internal sealed class ClassroomAnnouncementConfiguration : IEntityTypeConfiguration<ClassroomAnnouncement>
{
    public void Configure(EntityTypeBuilder<ClassroomAnnouncement> builder)
    {
        builder.ToTable("ClassroomAnnouncements");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ClassroomId)
            .IsRequired();

        builder.Property(x => x.AuthorId)
            .IsRequired();

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Content)
            .IsRequired()
            .HasMaxLength(5000);

        builder.Property(x => x.IsScheduled)
            .HasDefaultValue(false);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => new { x.ClassroomId, x.CreatedAt });

        builder.HasOne<Classroom>()
            .WithMany()
            .HasForeignKey(x => x.ClassroomId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
