using BuscaAi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuscaAi.Infrastructure.Persistence.Configurations;

public class DeliveryRequestConfiguration : IEntityTypeConfiguration<DeliveryRequest>
{
    public void Configure(EntityTypeBuilder<DeliveryRequest> builder)
    {
        builder.Property(x => x.ItemDescription).HasMaxLength(500).IsRequired();
        builder.Property(x => x.ItemDimensionsCm).HasMaxLength(50);
        builder.Property(x => x.PickupInstructions).HasMaxLength(1000);
        builder.Property(x => x.PickupPinHash).HasMaxLength(64);
        builder.Property(x => x.DeliveryPinHash).HasMaxLength(64);

        builder.Property(x => x.ItemCategory).HasConversion<string>().HasMaxLength(50);
        builder.Property(x => x.DeliveryMode).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);

        builder.Property(x => x.SuggestedPrice).HasPrecision(10, 2);
        builder.Property(x => x.MinSuggestedPrice).HasPrecision(10, 2);
        builder.Property(x => x.MaxSuggestedPrice).HasPrecision(10, 2);
        builder.Property(x => x.EstimatedItemValue).HasPrecision(10, 2);
    }
}
