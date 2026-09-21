using BuscaAi.Application.Common;
using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Application.Drivers.Commands.UpdateDriverLocation;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;
using FluentAssertions;

namespace BuscaAi.Tests.Application.Drivers;

public class UpdateDriverLocationCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenDriverIsOnline_UpdatesGeoAndPublishesRealtimeEvent()
    {
        var driver = new Driver(Guid.NewGuid(), "123", "Moto");
        driver.GoOnline();

        var driverRepository = new InMemoryDriverRepository(driver);
        var geoService = new SpyGeoLocationService();
        var notifier = new SpyRealtimeNotifier();

        var sut = new UpdateDriverLocationCommandHandler(driverRepository, geoService, notifier);

        await sut.Handle(new UpdateDriverLocationCommand(driver.Id, -8.05, -34.88), CancellationToken.None);

        driverRepository.UpdateCalled.Should().BeTrue();
        geoService.UpdateCalls.Should().HaveCount(1);
        geoService.UpdateCalls[0].setKey.Should().Be(GeoSetKeys.Drivers);
        notifier.DriverLocationEvents.Should().HaveCount(1);
        notifier.DriverLocationEvents[0].driverId.Should().Be(driver.Id);
    }

    [Fact]
    public async Task Handle_WhenDriverIsOffline_DoesNotUpdateGeo_ButPublishesRealtimeEvent()
    {
        var driver = new Driver(Guid.NewGuid(), "456", "Carro");
        driver.GoOffline();

        var driverRepository = new InMemoryDriverRepository(driver);
        var geoService = new SpyGeoLocationService();
        var notifier = new SpyRealtimeNotifier();

        var sut = new UpdateDriverLocationCommandHandler(driverRepository, geoService, notifier);

        await sut.Handle(new UpdateDriverLocationCommand(driver.Id, -8.06, -34.89), CancellationToken.None);

        geoService.UpdateCalls.Should().BeEmpty();
        notifier.DriverLocationEvents.Should().HaveCount(1);
    }

    private sealed class InMemoryDriverRepository(Driver driver) : IDriverRepository
    {
        public bool UpdateCalled { get; private set; }

        public Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult<Driver?>(driver);

        public Task<Driver?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
            => Task.FromResult(driver.UserId == userId ? driver : null);

        public Task AddAsync(Driver driver, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task UpdateAsync(Driver driver, CancellationToken cancellationToken)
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
