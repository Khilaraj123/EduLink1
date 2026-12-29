using EduLink.Domain.Classrooms.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Classrooms;

internal sealed class LiveSessionConfiguration : IEntityTypeConfiguration<LiveSession>
{
    public void Configure(EntityTypeBuilder<LiveSession> builder)
    {
        builder.ToTable("LiveSessions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.MeetingRoomId).IsRequired().HasMaxLength(64);
        builder.Property(x => x.RecordingUrl).HasMaxLength(1000);

        builder.HasMany(x => x.AttendanceRecords)
            .WithOne()
            .HasForeignKey(a => a.LiveSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ClassroomId);
        builder.HasIndex(x => x.MeetingRoomId).IsUnique();
    }
}

internal sealed class SessionAttendanceConfiguration : IEntityTypeConfiguration<SessionAttendance>
{
    public void Configure(EntityTypeBuilder<SessionAttendance> builder)
    {
        builder.ToTable("SessionAttendances");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => new { x.LiveSessionId, x.StudentId }).IsUnique();
    }
}

internal sealed class ClassroomNoteConfiguration : IEntityTypeConfiguration<ClassroomNote>
{
    public void Configure(EntityTypeBuilder<ClassroomNote> builder)
    {
        builder.ToTable("ClassroomNotes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(250);
        builder.Property(x => x.Content).IsRequired().HasMaxLength(10000);
        builder.Property(x => x.FileUrl).HasMaxLength(1000);
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.HasIndex(x => x.ClassroomId);
    }
}
