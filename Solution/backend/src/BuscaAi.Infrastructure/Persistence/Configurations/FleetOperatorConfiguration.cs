using BuscaAi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuscaAi.Infrastructure.Persistence.Configurations;

public sealed class FleetOperatorConfiguration : IEntityTypeConfiguration<FleetOperator>
{
    public void Configure(EntityTypeBuilder<FleetOperator> builder)
    {
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}
