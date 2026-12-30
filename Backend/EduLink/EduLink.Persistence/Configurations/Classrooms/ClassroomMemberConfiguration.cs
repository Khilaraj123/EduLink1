using EduLink.Domain.Classrooms.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Classrooms;

internal sealed class ClassroomMemberConfiguration : IEntityTypeConfiguration<ClassroomMember>
{
    public void Configure(EntityTypeBuilder<ClassroomMember> builder)
    {
        builder.ToTable("ClassroomMembers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ClassroomId)
            .IsRequired();

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.Role)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.JoinedAt)
            .IsRequired();

        builder.HasIndex(x => new { x.ClassroomId, x.UserId })
            .IsUnique();

        builder.HasOne<Classroom>()
            .WithMany()
            .HasForeignKey(x => x.ClassroomId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
