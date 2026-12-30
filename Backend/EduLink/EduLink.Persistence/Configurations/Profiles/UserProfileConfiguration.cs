using EduLink.Domain.Profiles.Aggregates;
using EduLink.Domain.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Profiles;

internal sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("UserProfiles");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever();

        builder.Property(p => p.UserId)
            .IsRequired();

        builder.HasIndex(p => p.UserId)
            .IsUnique();

        builder.Property(p => p.Headline)
            .HasMaxLength(200);

        builder.Property(p => p.Location)
            .HasMaxLength(200);

        builder.Property(p => p.IsPublic)
            .IsRequired()
            .HasDefaultValue(true);

        builder.OwnsMany(p => p.Skills, skillBuilder =>
        {
            skillBuilder.ToTable("ProfileSkills");
            skillBuilder.Property<Guid>("Id");
            skillBuilder.HasKey("Id");
            skillBuilder.WithOwner().HasForeignKey("UserProfileId");
            skillBuilder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);
            skillBuilder.Property(s => s.Endorsements)
                .IsRequired()
                .HasDefaultValue(0);
        });

        builder.HasMany(p => p.Links)
            .WithOne()
            .HasForeignKey("UserProfileId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
