using EduLink.Domain.Profiles.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Profiles;

internal sealed class ProfileProjectConfiguration : IEntityTypeConfiguration<ProfileProject>
{
    public void Configure(EntityTypeBuilder<ProfileProject> builder)
    {
        builder.ToTable("ProfileProjects");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).IsRequired().HasMaxLength(3000);
        builder.Property(x => x.ProjectUrl).HasMaxLength(1000);
        builder.Property(x => x.TechTags).HasMaxLength(500);
        builder.HasIndex(x => x.UserId);
    }
}

internal sealed class SkillEndorsementConfiguration : IEntityTypeConfiguration<SkillEndorsement>
{
    public void Configure(EntityTypeBuilder<SkillEndorsement> builder)
    {
        builder.ToTable("SkillEndorsements");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.SkillName).IsRequired().HasMaxLength(100);
        builder.HasIndex(x => new { x.ProfileUserId, x.EndorserUserId, x.SkillName }).IsUnique();
    }
}

internal sealed class DirectMessageConfiguration : IEntityTypeConfiguration<DirectMessage>
{
    public void Configure(EntityTypeBuilder<DirectMessage> builder)
    {
        builder.ToTable("DirectMessages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Body).IsRequired().HasMaxLength(4000);
        builder.HasIndex(x => new { x.SenderId, x.RecipientId, x.SentAt });
        builder.HasIndex(x => new { x.RecipientId, x.ReadAt });
    }
}
