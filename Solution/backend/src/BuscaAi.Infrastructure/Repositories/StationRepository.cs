using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public class StationRepository(BuscaAiDbContext dbContext) : IStationRepository
{
    public Task<Station?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => dbContext.Stations.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task AddAsync(Station station, CancellationToken cancellationToken)
    {
        await dbContext.Stations.AddAsync(station, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
