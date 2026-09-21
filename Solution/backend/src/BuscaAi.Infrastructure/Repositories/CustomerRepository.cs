using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Application.Customers;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public sealed class CustomerRepository(BuscaAiDbContext db) : ICustomerRepository
{
    public async Task AddAddressAsync(Address address, CancellationToken cancellationToken)
    {
        db.Addresses.Add(address);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CustomerAddressDto>> ListAddressesAsync(Guid userId, CancellationToken cancellationToken)
        => (await db.Addresses.AsNoTracking().Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id).ToListAsync(cancellationToken))
            .Select(x => MapAddress(x)!).ToList();

    public async Task<CustomerDeliveryPage> ListDeliveriesAsync(Guid customerId, int page, CancellationToken cancellationToken)
    {
        const int pageSize = 20;
        var requests = await db.DeliveryRequests.AsNoTracking().Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize + 1).ToListAsync(cancellationToken);
        return new(await MapDeliveriesAsync(requests.Take(pageSize).ToList(), cancellationToken), page, requests.Count > pageSize);
    }

    public async Task<CustomerDeliveryDto?> GetDeliveryAsync(Guid customerId, Guid id, CancellationToken cancellationToken)
    {
        var request = await db.DeliveryRequests.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && x.CustomerId == customerId, cancellationToken);
        return request is null ? null : (await MapDeliveriesAsync([request], cancellationToken)).Single();
    }

    private async Task<IReadOnlyList<CustomerDeliveryDto>> MapDeliveriesAsync(List<DeliveryRequest> requests, CancellationToken cancellationToken)
    {
        var addressIds = requests.SelectMany(x => new[] { x.PickupAddressId, x.DeliveryAddressId }).Distinct().ToArray();
        var addresses = await db.Addresses.AsNoTracking().Where(x => addressIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, cancellationToken);
        var offerIds = requests.Where(x => x.SelectedOfferId.HasValue).Select(x => x.SelectedOfferId!.Value).ToArray();
        var driverPrices = await db.DriverOffers.AsNoTracking().Where(x => offerIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.ProposedPrice, cancellationToken);
        var dronePrices = await db.DroneOffers.AsNoTracking().Where(x => offerIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.ProposedPrice, cancellationToken);
        return requests.Select(x =>
        {
            var prices = x.DeliveryMode == DeliveryMode.Driver ? driverPrices : dronePrices;
            decimal? acceptedPrice = x.SelectedOfferId is Guid offerId && prices.TryGetValue(offerId, out var price) ? price : null;
            return new CustomerDeliveryDto(x.Id, x.ItemDescription, x.DeliveryMode.ToString(), x.Status.ToString(),
                x.SuggestedPrice, x.MinSuggestedPrice, x.MaxSuggestedPrice, x.SelectedOfferId, acceptedPrice, x.CreatedAt,
                MapAddress(addresses.GetValueOrDefault(x.PickupAddressId)), MapAddress(addresses.GetValueOrDefault(x.DeliveryAddressId)), x.PickupInstructions);
        }).ToList();
    }

    private static CustomerAddressDto? MapAddress(Address? address) => address is null ? null : new(
        address.Id, address.Street, address.Number, address.Complement, address.City, address.State,
        address.ZipCode, address.Latitude, address.Longitude);
}
