using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(oi => oi.Id);

        builder.Property(oi => oi.OrderId)
            .IsRequired();

        builder.Property(oi => oi.ProductId)
            .IsRequired();

        builder.Property(oi => oi.Quantity)
            .IsRequired()
            .HasDefaultValue(1);

        builder.OwnsOne(oi => oi.UnitPrice, unitPrice =>
        {
            unitPrice.Property(up => up.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasColumnName("UnitPrice");

            unitPrice.Property(up => up.Currency)
                .IsRequired()
                .HasMaxLength(3)
                .HasDefaultValue("USD")
                .HasColumnName("UnitPriceCurrency");
        });

        builder.OwnsOne(oi => oi.TotalPrice, totalPrice =>
        {
            totalPrice.Property(tp => tp.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasColumnName("TotalPrice");

            totalPrice.Property(tp => tp.Currency)
                .IsRequired()
                .HasMaxLength(3)
                .HasDefaultValue("USD")
                .HasColumnName("TotalPriceCurrency");
        });

        builder.Property(oi => oi.IsDeleted)
            .HasDefaultValue(false);

        builder.Property(oi => oi.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // Indexes
        builder.HasIndex(oi => oi.OrderId);
        builder.HasIndex(oi => oi.ProductId);
        builder.HasIndex(oi => oi.IsDeleted);

        // Relationships
        builder.HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

