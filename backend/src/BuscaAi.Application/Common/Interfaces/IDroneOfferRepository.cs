using BuscaAi.Domain.Entities;

namespace BuscaAi.Application.Common.Interfaces;

public interface IDroneOfferRepository
{
    Task AddAsync(DroneOffer offer, CancellationToken cancellationToken);
    Task<DroneOffer?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<DroneOffer>> ListByDeliveryRequestIdAsync(Guid deliveryRequestId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
