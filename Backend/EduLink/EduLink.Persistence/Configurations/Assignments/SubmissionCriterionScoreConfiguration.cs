using EduLink.Domain.Assessments.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Assignments;

internal sealed class SubmissionCriterionScoreConfiguration : IEntityTypeConfiguration<SubmissionCriterionScore>
{
    public void Configure(EntityTypeBuilder<SubmissionCriterionScore> builder)
    {
        builder.ToTable("SubmissionCriterionScores");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.SubmissionId).IsRequired();
        builder.Property(x => x.CriterionId).IsRequired();
        builder.Property(x => x.PointsAwarded).HasPrecision(6, 2).IsRequired();
        builder.Property(x => x.Comment).HasMaxLength(1000);

        builder.HasIndex(x => new { x.SubmissionId, x.CriterionId }).IsUnique();
    }
}
