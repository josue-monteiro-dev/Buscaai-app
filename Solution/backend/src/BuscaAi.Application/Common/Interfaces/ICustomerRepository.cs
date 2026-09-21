using BuscaAi.Application.Customers;
using BuscaAi.Domain.Entities;

namespace BuscaAi.Application.Common.Interfaces;

public interface ICustomerRepository
{
    Task AddAddressAsync(Address address, CancellationToken cancellationToken);
    Task<IReadOnlyList<CustomerAddressDto>> ListAddressesAsync(Guid userId, CancellationToken cancellationToken);
    Task<CustomerDeliveryPage> ListDeliveriesAsync(Guid customerId, int page, CancellationToken cancellationToken);
    Task<CustomerDeliveryDto?> GetDeliveryAsync(Guid customerId, Guid id, CancellationToken cancellationToken);
}
