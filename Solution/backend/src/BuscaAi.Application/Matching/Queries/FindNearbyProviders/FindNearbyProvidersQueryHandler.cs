using BuscaAi.Application.Common;
using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Constants;
using BuscaAi.Domain.Enums;
using BuscaAi.Domain.Services;
using MediatR;

namespace BuscaAi.Application.Matching.Queries.FindNearbyProviders;

// Implementa o algoritmo de matching da seção 15 do PRODUCT_SPEC: busca por raio via Redis GEO, seguida de filtros de negócio.
public class FindNearbyProvidersQueryHandler(
    IDeliveryRequestRepository deliveryRequestRepository,
    IAddressRepository addressRepository,
    IGeoLocationService geoLocationService,
    IDriverRepository driverRepository,
    IDroneRepository droneRepository) : IRequestHandler<FindNearbyProvidersQuery, IReadOnlyList<NearbyProviderDto>>
{
    public async Task<IReadOnlyList<NearbyProviderDto>> Handle(FindNearbyProvidersQuery request, CancellationToken cancellationToken)
    {
        var deliveryRequest = await deliveryRequestRepository.GetByIdAsync(request.DeliveryRequestId, cancellationToken)
            ?? throw new KeyNotFoundException($"Solicitação '{request.DeliveryRequestId}' não encontrada.");

        var pickupAddress = await addressRepository.GetByIdAsync(deliveryRequest.PickupAddressId, cancellationToken)
            ?? throw new KeyNotFoundException($"Endereço de retirada '{deliveryRequest.PickupAddressId}' não encontrado.");

        return deliveryRequest.DeliveryMode == DeliveryMode.Driver
            ? await FindNearbyDriversAsync(pickupAddress.Latitude, pickupAddress.Longitude, cancellationToken)
            : await FindNearbyDronesAsync(deliveryRequest, pickupAddress.Latitude, pickupAddress.Longitude, cancellationToken);
    }

    private async Task<IReadOnlyList<NearbyProviderDto>> FindNearbyDriversAsync(double pickupLatitude, double pickupLongitude, CancellationToken cancellationToken)
    {
        var nearby = await geoLocationService.FindNearbyAsync(GeoSetKeys.Drivers, pickupLatitude, pickupLongitude, DeliveryRules.DriverMatchRadiusKm, cancellationToken);

        var results = new List<NearbyProviderDto>();
        foreach (var candidate in nearby)
        {
            if (!Guid.TryParse(candidate.MemberId, out var driverId))
            {
                continue;
            }

            var driver = await driverRepository.GetByIdAsync(driverId, cancellationToken);
            if (driver is null || !driver.IsOnline)
            {
                continue;
            }

            results.Add(new NearbyProviderDto(driver.Id, null, candidate.DistanceKm));
        }

        return results;
    }

    private async Task<IReadOnlyList<NearbyProviderDto>> FindNearbyDronesAsync(
        Domain.Entities.DeliveryRequest deliveryRequest, double pickupLatitude, double pickupLongitude, CancellationToken cancellationToken)
    {
        var deliveryAddress = await addressRepository.GetByIdAsync(deliveryRequest.DeliveryAddressId, cancellationToken)
            ?? throw new KeyNotFoundException($"Endereço de entrega '{deliveryRequest.DeliveryAddressId}' não encontrado.");

        var nearby = await geoLocationService.FindNearbyAsync(GeoSetKeys.Drones, pickupLatitude, pickupLongitude, DeliveryRules.DroneMatchRadiusKm, cancellationToken);

        var results = new List<NearbyProviderDto>();
        foreach (var candidate in nearby)
        {
            if (!Guid.TryParse(candidate.MemberId, out var droneId))
            {
                continue;
            }

            var drone = await droneRepository.GetByIdAsync(droneId, cancellationToken);
            if (drone is null || drone.Status != DroneStatus.Available)
            {
                continue;
            }

            if (deliveryRequest.ItemWeightGrams is int itemWeightGrams && !drone.CanCarry(itemWeightGrams))
            {
                continue;
            }

            if (!DroneRangeCalculator.HasSufficientRange(drone, pickupLatitude, pickupLongitude, deliveryAddress.Latitude, deliveryAddress.Longitude))
            {
                continue;
            }

            results.Add(new NearbyProviderDto(drone.Id, drone.FleetOperatorId, candidate.DistanceKm));
        }

        return results.OrderBy(r => r.DistanceKm).ToList();
    }
}
