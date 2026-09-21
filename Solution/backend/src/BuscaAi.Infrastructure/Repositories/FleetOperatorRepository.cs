using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public class FleetOperatorRepository(BuscaAiDbContext dbContext) : IFleetOperatorRepository
{
    public Task<FleetOperator?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => dbContext.FleetOperators.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

    public async Task AddAsync(FleetOperator fleetOperator, CancellationToken cancellationToken)
    {
        await dbContext.FleetOperators.AddAsync(fleetOperator, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
