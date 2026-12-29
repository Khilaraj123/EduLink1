using EduLink.Domain.Institutions.Aggregrates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Institutions;

internal sealed class InstitutionMemberConfiguration : IEntityTypeConfiguration<InstitutionMember>
{
    public void Configure(EntityTypeBuilder<InstitutionMember> builder)
    {
        builder.ToTable("InstitutionMembers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Role).HasConversion<string>().HasMaxLength(30);
        builder.HasIndex(x => new { x.InstitutionId, x.UserId }).IsUnique();
    }
}

internal sealed class CohortConfiguration : IEntityTypeConfiguration<Cohort>
{
    public void Configure(EntityTypeBuilder<Cohort> builder)
    {
        builder.ToTable("Cohorts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.HasQueryFilter(x => !x.IsDeleted);

        builder.HasMany(x => x.Members)
            .WithOne()
            .HasForeignKey(m => m.CohortId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.InstitutionId);
    }
}

internal sealed class CohortMemberConfiguration : IEntityTypeConfiguration<CohortMember>
{
    public void Configure(EntityTypeBuilder<CohortMember> builder)
    {
        builder.ToTable("CohortMembers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => new { x.CohortId, x.UserId }).IsUnique();
    }
}
