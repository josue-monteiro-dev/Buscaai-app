using BuscaAi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuscaAi.Infrastructure.Persistence.Configurations;

public class FlightPlanConfiguration : IEntityTypeConfiguration<FlightPlan>
{
    public void Configure(EntityTypeBuilder<FlightPlan> builder)
    {
        builder.Property(x => x.RouteWaypoints).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
    }
}
