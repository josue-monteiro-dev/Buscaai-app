using BuscaAi.Application.Common;
using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Application.Matching.Queries.FindNearbyProviders;
using BuscaAi.Domain.Constants;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;
using FluentAssertions;

namespace BuscaAi.Tests.Application.Matching;

public class FindNearbyProvidersQueryHandlerTests
{
    [Fact]
    public async Task Handle_ForDriverMode_ReturnsOnlyOnlineDriversFromGeoCandidates()
    {
        var deliveryRequest = new DeliveryRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Documentos",
            ItemCategory.Documents,
            DeliveryMode.Driver,
            suggestedPrice: 20m,
            minSuggestedPrice: 18m,
            maxSuggestedPrice: 22m);

        var pickup = new Address("A", "1", "Recife", "PE", "50000-000", -8.05, -34.88);

        var onlineDriver = new Driver(Guid.NewGuid(), "123", "Moto");
        onlineDriver.GoOnline();

        var offlineDriver = new Driver(Guid.NewGuid(), "456", "Carro");
        offlineDriver.GoOffline();

        var geoService = new InMemoryGeoLocationService(new[]
        {
            new NearbyGeoResult(onlineDriver.Id.ToString(), 0.6),
            new NearbyGeoResult("not-a-guid", 0.7),
            new NearbyGeoResult(offlineDriver.Id.ToString(), 0.8)
        });

        var sut = new FindNearbyProvidersQueryHandler(
            new InMemoryDeliveryRequestRepository(deliveryRequest),
            new InMemoryAddressRepository(
                (deliveryRequest.PickupAddressId, pickup),
                (deliveryRequest.DeliveryAddressId, pickup)),
            geoService,
            new InMemoryDriverRepository((onlineDriver.Id, onlineDriver), (offlineDriver.Id, offlineDriver)),
            new InMemoryDroneRepository());

        var result = await sut.Handle(new FindNearbyProvidersQuery(deliveryRequest.Id), CancellationToken.None);

        result.Should().HaveCount(1);
        result[0].ProviderId.Should().Be(onlineDriver.Id);
        result[0].FleetOperatorId.Should().BeNull();
        result[0].DistanceKm.Should().Be(0.6);
        geoService.LastSetKey.Should().Be(GeoSetKeys.Drivers);
        geoService.LastRadiusKm.Should().Be(DeliveryRules.DriverMatchRadiusKm);
    }

    [Fact]
    public async Task Handle_ForDroneMode_FiltersByAvailabilityPayloadAndRange_AndOrdersByDistance()
    {
        var deliveryRequest = new DeliveryRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Notebook",
            ItemCategory.Electronics,
            DeliveryMode.Drone,
            suggestedPrice: 30m,
            minSuggestedPrice: 27m,
            maxSuggestedPrice: 33m,
            itemWeightGrams: 1000);

        var pickup = new Address("A", "1", "Recife", "PE", "50000-000", -8.0500, -34.8800);
        var delivery = new Address("B", "2", "Recife", "PE", "50000-001", -8.0550, -34.8850);

        var acceptedDrone = new Drone(Guid.NewGuid(), "Model A", 1500, 50_000);
        acceptedDrone.UpdateTelemetry(-8.0495, -34.8795, 100);

        var heavyOnlyDrone = new Drone(Guid.NewGuid(), "Model B", 500, 50_000);
        heavyOnlyDrone.UpdateTelemetry(-8.0495, -34.8795, 100);

        var outOfRangeDrone = new Drone(Guid.NewGuid(), "Model C", 1500, 500);
        outOfRangeDrone.UpdateTelemetry(-8.0495, -34.8795, 30);

        var unavailableDrone = new Drone(Guid.NewGuid(), "Model D", 1500, 50_000);
        unavailableDrone.ChangeStatus(DroneStatus.Maintenance);
        unavailableDrone.UpdateTelemetry(-8.0495, -34.8795, 100);

        var geoService = new InMemoryGeoLocationService(new[]
        {
            new NearbyGeoResult(outOfRangeDrone.Id.ToString(), 0.5),
            new NearbyGeoResult(acceptedDrone.Id.ToString(), 0.7),
            new NearbyGeoResult(heavyOnlyDrone.Id.ToString(), 0.3),
            new NearbyGeoResult(unavailableDrone.Id.ToString(), 0.2)
        });

        var sut = new FindNearbyProvidersQueryHandler(
            new InMemoryDeliveryRequestRepository(deliveryRequest),
            new InMemoryAddressRepository(
                (deliveryRequest.PickupAddressId, pickup),
                (deliveryRequest.DeliveryAddressId, delivery)),
            geoService,
            new InMemoryDriverRepository(),
            new InMemoryDroneRepository(
                (acceptedDrone.Id, acceptedDrone),
                (heavyOnlyDrone.Id, heavyOnlyDrone),
                (outOfRangeDrone.Id, outOfRangeDrone),
                (unavailableDrone.Id, unavailableDrone)));

        var result = await sut.Handle(new FindNearbyProvidersQuery(deliveryRequest.Id), CancellationToken.None);

        result.Should().HaveCount(1);
        result[0].ProviderId.Should().Be(acceptedDrone.Id);
        result[0].FleetOperatorId.Should().Be(acceptedDrone.FleetOperatorId);
        result[0].DistanceKm.Should().Be(0.7);
        geoService.LastSetKey.Should().Be(GeoSetKeys.Drones);
        geoService.LastRadiusKm.Should().Be(DeliveryRules.DroneMatchRadiusKm);
    }

    private sealed class InMemoryDeliveryRequestRepository(DeliveryRequest deliveryRequest) : IDeliveryRequestRepository
    {
        public Task AddAsync(DeliveryRequest deliveryRequest, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<DeliveryRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<DeliveryRequest?>(deliveryRequest);
        public Task UpdateAsync(DeliveryRequest deliveryRequest, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class InMemoryAddressRepository(params (Guid id, Address address)[] addresses) : IAddressRepository
    {
        private readonly Dictionary<Guid, Address> _addresses = addresses.ToDictionary(k => k.id, v => v.address);

        public Task<Address?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult(_addresses.TryGetValue(id, out var address) ? address : null);
    }

    private sealed class InMemoryGeoLocationService(IReadOnlyList<NearbyGeoResult> nearby) : IGeoLocationService
    {
        public string? LastSetKey { get; private set; }
        public double LastRadiusKm { get; private set; }

        public Task UpdateLocationAsync(string setKey, string memberId, double latitude, double longitude, CancellationToken cancellationToken)
            => Task.CompletedTask;

        public Task<IReadOnlyList<NearbyGeoResult>> FindNearbyAsync(string setKey, double latitude, double longitude, double radiusKm, CancellationToken cancellationToken)
        {
            LastSetKey = setKey;
            LastRadiusKm = radiusKm;
            return Task.FromResult(nearby);
        }

        public Task RemoveAsync(string setKey, string memberId, CancellationToken cancellationToken)
            => Task.CompletedTask;
    }

    private sealed class InMemoryDriverRepository(params (Guid id, Driver driver)[] drivers) : IDriverRepository
    {
        private readonly Dictionary<Guid, Driver> _drivers = drivers.ToDictionary(k => k.id, v => v.driver);

        public Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult(_drivers.TryGetValue(id, out var driver) ? driver : null);

        public Task<Driver?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
            => Task.FromResult(_drivers.Values.FirstOrDefault(x => x.UserId == userId));

        public Task AddAsync(Driver driver, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task UpdateAsync(Driver driver, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class InMemoryDroneRepository(params (Guid id, Drone drone)[] drones) : IDroneRepository
    {
        private readonly Dictionary<Guid, Drone> _drones = drones.ToDictionary(k => k.id, v => v.drone);

        public Task<Drone?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult(_drones.TryGetValue(id, out var drone) ? drone : null);

        public Task AddAsync(Drone drone, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task UpdateAsync(Drone drone, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
