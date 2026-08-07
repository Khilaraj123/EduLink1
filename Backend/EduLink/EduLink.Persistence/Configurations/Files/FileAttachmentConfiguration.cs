using EduLink.Domain.Files.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Files;

internal sealed class FileAttachmentConfiguration : IEntityTypeConfiguration<FileAttachment>
{
    public void Configure(EntityTypeBuilder<FileAttachment> builder)
    {
        builder.ToTable("FileAttachments");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Id)
            .ValueGeneratedNever();

        builder.Property(f => f.FileUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.OwnsOne(f => f.Metadata, metaBuilder =>
        {
            metaBuilder.Property(m => m.FileName)
                .HasColumnName("FileName")
                .IsRequired()
                .HasMaxLength(255);

            metaBuilder.Property(m => m.ContentType)
                .HasColumnName("ContentType")
                .IsRequired()
                .HasMaxLength(100);

            metaBuilder.Property(m => m.FileSize)
                .HasColumnName("FileSize")
                .IsRequired();
        });

        builder.Property(f => f.UploadedById)
            .IsRequired();

        builder.Property(f => f.QuestionId)
            .IsRequired(false);

        builder.Property(f => f.AssignmentId)
            .IsRequired(false);

        builder.Property(f => f.SubmissionId)
            .IsRequired(false);

        builder.Property(f => f.LessonId)
            .IsRequired(false);

        // Soft delete query filter
        builder.HasQueryFilter(f => !f.IsDeleted);

        builder.Property(f => f.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasIndex(f => f.UploadedById);
        builder.HasIndex(f => f.QuestionId);
        builder.HasIndex(f => f.AssignmentId);
        builder.HasIndex(f => f.SubmissionId);
        builder.HasIndex(f => f.LessonId);
    }
}
