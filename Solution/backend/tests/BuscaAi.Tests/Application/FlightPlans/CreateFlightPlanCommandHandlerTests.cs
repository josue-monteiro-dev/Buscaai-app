using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Application.FlightPlans.Commands.CreateFlightPlan;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;
using FluentAssertions;

namespace BuscaAi.Tests.Application.FlightPlans;

public class CreateFlightPlanCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenRouteAndWeatherAreSafe_ApprovesFlightPlanAndUpdatesDeliveryRequest()
    {
        var deliveryRequest = BuildDroneDeliveryRequest();
        var droneId = Guid.NewGuid();
        var acceptedOffer = new DroneOffer(deliveryRequest.Id, droneId, Guid.NewGuid(), 30m, DateTimeOffset.UtcNow.AddMinutes(2));
        acceptedOffer.Accept();
        deliveryRequest.MarkSearchingProvider();
        deliveryRequest.SelectOffer(acceptedOffer.Id);

        var drone = new Drone(acceptedOffer.FleetOperatorId, "Mavic", 2000, 20_000);
        var pickupAddress = new Address("A", "1", "Recife", "PE", "50000-000", -8.05, -34.88);
        var deliveryAddress = new Address("B", "2", "Recife", "PE", "50000-001", -8.07, -34.90);

        var deliveryRequestRepository = new InMemoryDeliveryRequestRepository(deliveryRequest);
        var addressRepository = new InMemoryAddressRepository(
            (deliveryRequest.PickupAddressId, pickupAddress),
            (deliveryRequest.DeliveryAddressId, deliveryAddress));
        var flightPlanRepository = new InMemoryFlightPlanRepository();
        var droneOfferRepository = new InMemoryDroneOfferRepository(acceptedOffer);
        var droneRepository = new InMemoryDroneRepository(droneId, drone);
        var noFlyZoneProvider = new StubNoFlyZoneProvider(isRouteClear: true);
        var weatherProvider = new StubWeatherProvider(isSafe: true);

        var sut = new CreateFlightPlanCommandHandler(
            deliveryRequestRepository,
            addressRepository,
            flightPlanRepository,
            droneOfferRepository,
            droneRepository,
            noFlyZoneProvider,
            weatherProvider);

        var result = await sut.Handle(new CreateFlightPlanCommand(deliveryRequest.Id, droneId), CancellationToken.None);

        result.Should().NotBeEmpty();
        flightPlanRepository.AddedFlightPlan.Should().NotBeNull();
        flightPlanRepository.AddedFlightPlan!.Id.Should().Be(result);
        flightPlanRepository.AddedFlightPlan.Status.Should().Be(FlightPlanStatus.Approved);
        deliveryRequest.Status.Should().Be(DeliveryRequestStatus.FlightPlanApproved);
        deliveryRequest.FlightPlanId.Should().Be(result);
        deliveryRequestRepository.UpdateCalled.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WhenRouteOrWeatherIsUnsafe_RejectsFlightPlanWithoutUpdatingDeliveryRequest()
    {
        var deliveryRequest = BuildDroneDeliveryRequest();
        var droneId = Guid.NewGuid();
        var acceptedOffer = new DroneOffer(deliveryRequest.Id, droneId, Guid.NewGuid(), 30m, DateTimeOffset.UtcNow.AddMinutes(2));
        acceptedOffer.Accept();
        deliveryRequest.MarkSearchingProvider();
        deliveryRequest.SelectOffer(acceptedOffer.Id);

        var drone = new Drone(acceptedOffer.FleetOperatorId, "Mavic", 2000, 20_000);
        var pickupAddress = new Address("A", "1", "Recife", "PE", "50000-000", -8.05, -34.88);
        var deliveryAddress = new Address("B", "2", "Recife", "PE", "50000-001", -8.07, -34.90);

        var deliveryRequestRepository = new InMemoryDeliveryRequestRepository(deliveryRequest);
        var addressRepository = new InMemoryAddressRepository(
            (deliveryRequest.PickupAddressId, pickupAddress),
            (deliveryRequest.DeliveryAddressId, deliveryAddress));
        var flightPlanRepository = new InMemoryFlightPlanRepository();
        var droneOfferRepository = new InMemoryDroneOfferRepository(acceptedOffer);
        var droneRepository = new InMemoryDroneRepository(droneId, drone);
        var noFlyZoneProvider = new StubNoFlyZoneProvider(isRouteClear: false);
        var weatherProvider = new StubWeatherProvider(isSafe: true);

        var sut = new CreateFlightPlanCommandHandler(
            deliveryRequestRepository,
            addressRepository,
            flightPlanRepository,
            droneOfferRepository,
            droneRepository,
            noFlyZoneProvider,
            weatherProvider);

        var result = await sut.Handle(new CreateFlightPlanCommand(deliveryRequest.Id, droneId), CancellationToken.None);

        flightPlanRepository.AddedFlightPlan.Should().NotBeNull();
        flightPlanRepository.AddedFlightPlan!.Id.Should().Be(result);
        flightPlanRepository.AddedFlightPlan.Status.Should().Be(FlightPlanStatus.Rejected);
        deliveryRequest.Status.Should().Be(DeliveryRequestStatus.ProviderSelected);
        deliveryRequest.FlightPlanId.Should().BeNull();
        deliveryRequestRepository.UpdateCalled.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_WhenDeliveryModeIsDriver_ThrowsInvalidOperationException()
    {
        var deliveryRequest = new DeliveryRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Documentos",
            ItemCategory.Documents,
            DeliveryMode.Driver,
            suggestedPrice: 15m,
            minSuggestedPrice: 13m,
            maxSuggestedPrice: 17m);

        var sut = new CreateFlightPlanCommandHandler(
            new InMemoryDeliveryRequestRepository(deliveryRequest),
            new InMemoryAddressRepository(),
            new InMemoryFlightPlanRepository(),
            new InMemoryDroneOfferRepository(null),
            new InMemoryDroneRepository(Guid.NewGuid(), null),
            new StubNoFlyZoneProvider(isRouteClear: true),
            new StubWeatherProvider(isSafe: true));

        var act = () => sut.Handle(new CreateFlightPlanCommand(deliveryRequest.Id, Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    private static DeliveryRequest BuildDroneDeliveryRequest() =>
        new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Notebook",
            ItemCategory.Electronics,
            DeliveryMode.Drone,
            suggestedPrice: 30m,
            minSuggestedPrice: 25m,
            maxSuggestedPrice: 35m,
            itemWeightGrams: 1200);

    private sealed class InMemoryDeliveryRequestRepository(DeliveryRequest? deliveryRequest) : IDeliveryRequestRepository
    {
        public bool UpdateCalled { get; private set; }
        public Task AddAsync(DeliveryRequest deliveryRequest, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<DeliveryRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(deliveryRequest);

        public Task UpdateAsync(DeliveryRequest deliveryRequest, CancellationToken cancellationToken)
        {
            UpdateCalled = true;
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryAddressRepository(params (Guid id, Address address)[] addresses) : IAddressRepository
    {
        private readonly Dictionary<Guid, Address> _addresses = addresses.ToDictionary(k => k.id, v => v.address);

        public Task<Address?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult(_addresses.TryGetValue(id, out var address) ? address : null);
    }

    private sealed class InMemoryFlightPlanRepository : IFlightPlanRepository
    {
        public FlightPlan? AddedFlightPlan { get; private set; }

        public Task AddAsync(FlightPlan flightPlan, CancellationToken cancellationToken)
        {
            AddedFlightPlan = flightPlan;
            return Task.CompletedTask;
        }

        public Task<FlightPlan?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult<FlightPlan?>(null);
    }

    private sealed class InMemoryDroneOfferRepository(DroneOffer? offer) : IDroneOfferRepository
    {
        public Task AddAsync(DroneOffer offer, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task<DroneOffer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult(offer);

        public Task<IReadOnlyList<DroneOffer>> ListByDeliveryRequestIdAsync(Guid deliveryRequestId, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<DroneOffer>>(Array.Empty<DroneOffer>());

        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class InMemoryDroneRepository(Guid expectedDroneId, Drone? drone) : IDroneRepository
    {
        public Task<Drone?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult(id == expectedDroneId ? drone : null);

        public Task AddAsync(Drone drone, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task UpdateAsync(Drone drone, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class StubNoFlyZoneProvider(bool isRouteClear) : INoFlyZoneProvider
    {
        public Task<bool> IsRouteClearAsync(IReadOnlyList<GeoPoint> waypoints, CancellationToken cancellationToken)
            => Task.FromResult(isRouteClear);
    }

    private sealed class StubWeatherProvider(bool isSafe) : IWeatherProvider
    {
        public Task<bool> IsSafeForFlightAsync(double latitude, double longitude, CancellationToken cancellationToken)
            => Task.FromResult(isSafe);
    }
}