using BuscaAi.Domain.Entities;

namespace BuscaAi.Application.Common.Interfaces;

public interface IFleetOperatorRepository
{
    Task<FleetOperator?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(FleetOperator fleetOperator, CancellationToken cancellationToken);
}
