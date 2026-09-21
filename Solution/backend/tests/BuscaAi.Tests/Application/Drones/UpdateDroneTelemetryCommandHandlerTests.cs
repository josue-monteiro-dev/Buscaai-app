using BuscaAi.Application.Common;
using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Application.Drones.Commands.UpdateDroneTelemetry;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;
using FluentAssertions;

namespace BuscaAi.Tests.Application.Drones;

public class UpdateDroneTelemetryCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenDroneIsAvailable_UpdatesGeoAndPublishesRealtimeEvent()
    {
        var drone = new Drone(Guid.NewGuid(), "Model A", 2000, 20_000);
        var droneRepository = new InMemoryDroneRepository(drone);
        var geoService = new SpyGeoLocationService();
        var notifier = new SpyRealtimeNotifier();

        var sut = new UpdateDroneTelemetryCommandHandler(droneRepository, geoService, notifier);

        await sut.Handle(new UpdateDroneTelemetryCommand(drone.Id, -8.05, -34.88, 77), CancellationToken.None);

        droneRepository.UpdateCalled.Should().BeTrue();
        geoService.UpdateCalls.Should().HaveCount(1);
        geoService.UpdateCalls[0].setKey.Should().Be(GeoSetKeys.Drones);
        notifier.DroneTelemetryEvents.Should().HaveCount(1);
        notifier.DroneTelemetryEvents[0].droneId.Should().Be(drone.Id);
        notifier.DroneTelemetryEvents[0].batteryPercentage.Should().Be(77);
        notifier.DroneTelemetryEvents[0].status.Should().Be(DroneStatus.Available);
    }

    [Fact]
    public async Task Handle_WhenDroneIsNotAvailable_DoesNotUpdateGeo_ButPublishesRealtimeEvent()
    {
        var drone = new Drone(Guid.NewGuid(), "Model B", 2000, 20_000);
        drone.ChangeStatus(DroneStatus.Maintenance);

        var droneRepository = new InMemoryDroneRepository(drone);
        var geoService = new SpyGeoLocationService();
        var notifier = new SpyRealtimeNotifier();

        var sut = new UpdateDroneTelemetryCommandHandler(droneRepository, geoService, notifier);

        await sut.Handle(new UpdateDroneTelemetryCommand(drone.Id, -8.06, -34.89, 55), CancellationToken.None);

        geoService.UpdateCalls.Should().BeEmpty();
        notifier.DroneTelemetryEvents.Should().HaveCount(1);
        notifier.DroneTelemetryEvents[0].status.Should().Be(DroneStatus.Maintenance);
    }

    private sealed class InMemoryDroneRepository(Drone drone) : IDroneRepository
    {
        public bool UpdateCalled { get; private set; }

        public Task<Drone?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult<Drone?>(drone);

        public Task AddAsync(Drone drone, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task UpdateAsync(Drone drone, CancellationToken cancellationToken)
        {
            UpdateCalled = true;
            return Task.CompletedTask;
        }
    }

    private sealed class SpyGeoLocationService : IGeoLocationService
    {
        public List<(string setKey, string memberId, double latitude, double longitude)> UpdateCalls { get; } = [];

        public Task UpdateLocationAsync(string setKey, string memberId, double latitude, double longitude, CancellationToken cancellationToken)
        {
            UpdateCalls.Add((setKey, memberId, latitude, longitude));
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<NearbyGeoResult>> FindNearbyAsync(string setKey, double latitude, double longitude, double radiusKm, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<NearbyGeoResult>>(Array.Empty<NearbyGeoResult>());

        public Task RemoveAsync(string setKey, string memberId, CancellationToken cancellationToken)
            => Task.CompletedTask;
    }

    private sealed class SpyRealtimeNotifier : IOperationsRealtimeNotifier
    {
        public List<(Guid deliveryRequestId, DeliveryRequestStatus status)> DeliveryStatusEvents { get; } = [];
        public List<(Guid driverId, double latitude, double longitude)> DriverLocationEvents { get; } = [];
        public List<(Guid droneId, double latitude, double longitude, int batteryPercentage, DroneStatus status)> DroneTelemetryEvents { get; } = [];

        public Task PublishDeliveryStatusUpdatedAsync(Guid deliveryRequestId, DeliveryRequestStatus status, CancellationToken cancellationToken)
        {
            DeliveryStatusEvents.Add((deliveryRequestId, status));
            return Task.CompletedTask;
        }

        public Task PublishDriverLocationUpdatedAsync(Guid driverId, double latitude, double longitude, CancellationToken cancellationToken)
        {
            DriverLocationEvents.Add((driverId, latitude, longitude));
            return Task.CompletedTask;
        }

        public Task PublishDroneTelemetryUpdatedAsync(Guid droneId, double latitude, double longitude, int batteryPercentage, DroneStatus status, CancellationToken cancellationToken)
        {
            DroneTelemetryEvents.Add((droneId, latitude, longitude, batteryPercentage, status));
            return Task.CompletedTask;
        }
    }
}