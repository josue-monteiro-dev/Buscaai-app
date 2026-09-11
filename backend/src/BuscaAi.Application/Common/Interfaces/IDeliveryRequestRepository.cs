using BuscaAi.Domain.Entities;

namespace BuscaAi.Application.Common.Interfaces;

public interface IDeliveryRequestRepository
{
    Task AddAsync(DeliveryRequest deliveryRequest, CancellationToken cancellationToken);
    Task<DeliveryRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task UpdateAsync(DeliveryRequest deliveryRequest, CancellationToken cancellationToken);
}
