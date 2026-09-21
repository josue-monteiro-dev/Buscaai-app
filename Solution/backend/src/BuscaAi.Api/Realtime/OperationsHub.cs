using BuscaAi.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BuscaAi.Api.Realtime;

public interface IOperationsClient
{
    Task DeliveryStatusUpdated(DeliveryStatusUpdatedMessage message);
    Task DriverLocationUpdated(DriverLocationUpdatedMessage message);
    Task DroneTelemetryUpdated(DroneTelemetryUpdatedMessage message);
}

[Authorize(Roles = "Admin,Ops,Support")]
public sealed class OperationsHub : Hub<IOperationsClient>
{
    public Task SubscribeOperations() => Groups.AddToGroupAsync(Context.ConnectionId, OperationsHubGroups.Operations);

    public Task UnsubscribeOperations() => Groups.RemoveFromGroupAsync(Context.ConnectionId, OperationsHubGroups.Operations);

    public Task SubscribeDelivery(Guid deliveryRequestId)
        => Groups.AddToGroupAsync(Context.ConnectionId, OperationsHubGroups.Delivery(deliveryRequestId));

    public Task UnsubscribeDelivery(Guid deliveryRequestId)
        => Groups.RemoveFromGroupAsync(Context.ConnectionId, OperationsHubGroups.Delivery(deliveryRequestId));

    public Task SubscribeDriver(Guid driverId)
        => Groups.AddToGroupAsync(Context.ConnectionId, OperationsHubGroups.Driver(driverId));

    public Task UnsubscribeDriver(Guid driverId)
        => Groups.RemoveFromGroupAsync(Context.ConnectionId, OperationsHubGroups.Driver(driverId));

    public Task SubscribeDrone(Guid droneId)
        => Groups.AddToGroupAsync(Context.ConnectionId, OperationsHubGroups.Drone(droneId));

    public Task UnsubscribeDrone(Guid droneId)
        => Groups.RemoveFromGroupAsync(Context.ConnectionId, OperationsHubGroups.Drone(droneId));
}

public static class OperationsHubGroups
{
    public const string Operations = "operations";

    public static string Delivery(Guid deliveryRequestId) => $"delivery:{deliveryRequestId:D}";
    public static string Driver(Guid driverId) => $"driver:{driverId:D}";
    public static string Drone(Guid droneId) => $"drone:{droneId:D}";
}

public record DeliveryStatusUpdatedMessage(Guid DeliveryRequestId, DeliveryRequestStatus Status, DateTimeOffset OccurredAt);
public record DriverLocationUpdatedMessage(Guid DriverId, double Latitude, double Longitude, DateTimeOffset OccurredAt);
public record DroneTelemetryUpdatedMessage(Guid DroneId, double Latitude, double Longitude, int BatteryPercentage, DroneStatus Status, DateTimeOffset OccurredAt);