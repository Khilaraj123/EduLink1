using EduLink.Domain.Community.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Community
{
    internal class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.ToTable("Questions");

            builder.HasKey(q => q.Id);

            builder.Property(q => q.Id)
                .ValueGeneratedNever();

            builder.Property(q => q.Title)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(q => q.Body)
                .IsRequired()
                .HasMaxLength(8000);

            builder.Property(q => q.AuthorId)
                .IsRequired();

            builder.Property(q => q.Scope)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("Global");

            builder.Property(q => q.ScopeId)
                .IsRequired(false);

            builder.Property(q => q.UpVoteCount)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(q => q.DownVoteCount)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(q => q.IsAnswered)
                .IsRequired()
                .HasDefaultValue(false);


            // Soft delete configuration
            builder.HasQueryFilter(q => !q.IsDeleted);

            builder.Property(q => q.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(q => q.DeletedAt)
                .IsRequired(false);

            builder.Property(q => q.CreatedAt)
                .IsRequired();


            // Relationships
            builder.HasMany(q => q.Answers)
                .WithOne()
                .HasForeignKey(a => a.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes for performance
            builder.HasIndex(q => q.AuthorId);
            builder.HasIndex(q => q.Scope);
            builder.HasIndex(q => new { q.Scope, q.ScopeId });
            builder.HasIndex(q => q.IsAnswered);
            builder.HasIndex(q => q.CreatedAt);
            builder.HasIndex(q => new { q.IsDeleted, q.CreatedAt });
        }
    }
}