using EduLink.Domain.Community.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Community
{
    internal class AnswerConfiguration : IEntityTypeConfiguration<Answer>
    {
        public void Configure(EntityTypeBuilder<Answer> builder)
        {
            builder.ToTable("Answers");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Id)
                .ValueGeneratedNever();

            builder.Property(a => a.QuestionId)
                .IsRequired();

            builder.Property(a => a.AuthorId)
                .IsRequired();

            builder.Property(a => a.Body)
                .IsRequired()
                .HasMaxLength(8000);

            builder.Property(a => a.UpVoteCount)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(a => a.DownVoteCount)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(a => a.IsAccepted)
                .IsRequired()
                .HasDefaultValue(false);

            // Soft delete configuration
            builder.HasQueryFilter(a => !a.IsDeleted);

            builder.Property(a => a.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(a => a.DeletedAt)
                .IsRequired(false);

            builder.Property(a => a.CreatedAt)
                .IsRequired();

            builder.Property(a => a.UpdatedAt)
                .IsRequired(false);

            // Indexes for performance
            builder.HasIndex(a => a.QuestionId);
            builder.HasIndex(a => a.AuthorId);
            builder.HasIndex(a => a.IsAccepted);
            builder.HasIndex(a => new { a.QuestionId, a.IsAccepted });
            builder.HasIndex(a => a.CreatedAt);
            builder.HasIndex(a => new { a.QuestionId, a.UpVoteCount });
        }
    }
}