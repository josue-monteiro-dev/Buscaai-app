using BuscaAi.Domain.Entities;

namespace BuscaAi.Application.Common.Interfaces;

public interface IDroneRepository
{
    Task<Drone?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(Drone drone, CancellationToken cancellationToken);
    Task UpdateAsync(Drone drone, CancellationToken cancellationToken);
}
