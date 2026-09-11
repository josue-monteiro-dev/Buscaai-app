using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public class DroneRepository(BuscaAiDbContext dbContext) : IDroneRepository
{
    public Task<Drone?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => dbContext.Drones.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public Task UpdateAsync(Drone drone, CancellationToken cancellationToken)
        => dbContext.SaveChangesAsync(cancellationToken);
}
