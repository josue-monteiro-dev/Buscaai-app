using BuscaAi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuscaAi.Infrastructure.Persistence.Configurations;

public class DriverOfferConfiguration : IEntityTypeConfiguration<DriverOffer>
{
    public void Configure(EntityTypeBuilder<DriverOffer> builder)
    {
        builder.Property(x => x.ProposedPrice).HasPrecision(10, 2);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
    }
}
