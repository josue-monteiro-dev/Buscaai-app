using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public class FlightPlanRepository(BuscaAiDbContext dbContext) : IFlightPlanRepository
{
    public async Task AddAsync(FlightPlan flightPlan, CancellationToken cancellationToken)
    {
        await dbContext.FlightPlans.AddAsync(flightPlan, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<FlightPlan?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => dbContext.FlightPlans.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
}
