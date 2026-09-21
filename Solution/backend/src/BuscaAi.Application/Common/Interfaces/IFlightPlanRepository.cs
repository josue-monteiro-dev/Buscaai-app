using BuscaAi.Domain.Entities;

namespace BuscaAi.Application.Common.Interfaces;

public interface IFlightPlanRepository
{
    Task AddAsync(FlightPlan flightPlan, CancellationToken cancellationToken);
    Task<FlightPlan?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
