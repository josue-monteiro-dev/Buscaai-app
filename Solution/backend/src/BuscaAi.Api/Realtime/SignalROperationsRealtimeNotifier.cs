using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Enums;
using Microsoft.AspNetCore.SignalR;

namespace BuscaAi.Api.Realtime;

public sealed class SignalROperationsRealtimeNotifier(IHubContext<OperationsHub, IOperationsClient> hubContext)
    : IOperationsRealtimeNotifier
{
    public Task PublishDeliveryStatusUpdatedAsync(Guid deliveryRequestId, DeliveryRequestStatus status, CancellationToken cancellationToken)
    {
        var message = new DeliveryStatusUpdatedMessage(deliveryRequestId, status, DateTimeOffset.UtcNow);
        return Task.WhenAll(
            hubContext.Clients.Group(OperationsHubGroups.Operations).DeliveryStatusUpdated(message),
            hubContext.Clients.Group(OperationsHubGroups.Delivery(deliveryRequestId)).DeliveryStatusUpdated(message));
    }

    public Task PublishDriverLocationUpdatedAsync(Guid driverId, double latitude, double longitude, CancellationToken cancellationToken)
    {
        var message = new DriverLocationUpdatedMessage(driverId, latitude, longitude, DateTimeOffset.UtcNow);
        return Task.WhenAll(
            hubContext.Clients.Group(OperationsHubGroups.Operations).DriverLocationUpdated(message),
            hubContext.Clients.Group(OperationsHubGroups.Driver(driverId)).DriverLocationUpdated(message));
    }

    public Task PublishDroneTelemetryUpdatedAsync(
        Guid droneId,
        double latitude,
        double longitude,
        int batteryPercentage,
        DroneStatus status,
        CancellationToken cancellationToken)
    {
        var message = new DroneTelemetryUpdatedMessage(droneId, latitude, longitude, batteryPercentage, status, DateTimeOffset.UtcNow);
        return Task.WhenAll(
            hubContext.Clients.Group(OperationsHubGroups.Operations).DroneTelemetryUpdated(message),
            hubContext.Clients.Group(OperationsHubGroups.Drone(droneId)).DroneTelemetryUpdated(message));
    }
}