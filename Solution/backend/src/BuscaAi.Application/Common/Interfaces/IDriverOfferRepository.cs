using BuscaAi.Domain.Entities;

namespace BuscaAi.Application.Common.Interfaces;

public interface IDriverOfferRepository
{
    Task AddAsync(DriverOffer offer, CancellationToken cancellationToken);
    Task<DriverOffer?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<DriverOffer>> ListByDeliveryRequestIdAsync(Guid deliveryRequestId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
