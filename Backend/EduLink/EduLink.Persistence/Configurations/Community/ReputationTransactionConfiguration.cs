using EduLink.Domain.Community.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Community;

internal class ReputationTransactionConfiguration : IEntityTypeConfiguration<ReputationTransaction>
{
    public void Configure(EntityTypeBuilder<ReputationTransaction> builder)
    {
        builder.ToTable("ReputationTransactions");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .ValueGeneratedNever();

        builder.Property(r => r.UserId)
            .IsRequired();

        builder.Property(r => r.Points)
            .IsRequired();

        builder.Property(r => r.Reason)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(40);

        builder.Property(r => r.SourceType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.SourceId)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.HasIndex(r => r.UserId);
        builder.HasIndex(r => r.CreatedAt);
        builder.HasIndex(r => new { r.UserId, r.Reason, r.SourceType, r.SourceId });
    }
}
