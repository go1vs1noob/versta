using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VerstaApp.Domain.Orders;

namespace VerstaApp.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id).HasColumnName("id");

        builder.Property(o => o.Number)
            .HasColumnName("number")
            .HasMaxLength(OrderConstants.NumberMaxLength)
            .IsRequired()
            .HasSentinel(string.Empty)
            .HasDefaultValueSql($"'DLV-' || lpad(nextval('{Sequences.OrderNumber}')::text, 4, '0')")
            .ValueGeneratedOnAdd();
        builder.HasIndex(o => o.Number).IsUnique();

        builder.Property(o => o.SenderCity)
            .HasColumnName("sender_city")
            .HasMaxLength(OrderConstants.CityMaxLength)
            .IsRequired();

        builder.Property(o => o.SenderAddress)
            .HasColumnName("sender_address")
            .HasMaxLength(OrderConstants.AddressMaxLength)
            .IsRequired();

        builder.Property(o => o.ReceiverCity)
            .HasColumnName("receiver_city")
            .HasMaxLength(OrderConstants.CityMaxLength)
            .IsRequired();

        builder.Property(o => o.ReceiverAddress)
            .HasColumnName("receiver_address")
            .HasMaxLength(OrderConstants.AddressMaxLength)
            .IsRequired();

        builder.Property(o => o.WeightKg)
            .HasColumnName("weight_kg")
            .HasPrecision(OrderConstants.WeightPrecision, OrderConstants.WeightScale);

        builder.Property(o => o.PickupDate)
            .HasColumnName("pickup_date")
            .HasColumnType("date");

        builder.Property(o => o.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .HasColumnType("timestamp with time zone")
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        builder.HasIndex(o => o.CreatedAtUtc);
    }
}
