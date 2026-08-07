using EduLink.Domain.Payments.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduLink.Persistence.Configurations.Payments;

internal sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever();

        builder.Property(p => p.UserId)
            .IsRequired();

        builder.Property(p => p.CourseId)
            .IsRequired();

        builder.OwnsOne(p => p.Amount, amountBuilder =>
        {
            amountBuilder.Property(a => a.Amount)
                .HasColumnName("Amount")
                .HasPrecision(18, 2)
                .IsRequired();

            amountBuilder.Property(a => a.Currency)
                .HasColumnName("Currency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(p => p.GatewayTransactionId)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.FailureReason)
            .HasMaxLength(1000);

        builder.HasIndex(p => p.UserId);
        builder.HasIndex(p => p.CourseId);
        builder.HasIndex(p => p.GatewayTransactionId)
            .IsUnique();
    }
}
