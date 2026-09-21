using BuscaAi.Domain.Enums;

namespace BuscaAi.Application.Common.Interfaces;

public interface IOperationsRealtimeNotifier
{
    Task PublishDeliveryStatusUpdatedAsync(Guid deliveryRequestId, DeliveryRequestStatus status, CancellationToken cancellationToken);
    Task PublishDriverLocationUpdatedAsync(Guid driverId, double latitude, double longitude, CancellationToken cancellationToken);
    Task PublishDroneTelemetryUpdatedAsync(Guid droneId, double latitude, double longitude, int batteryPercentage, DroneStatus status, CancellationToken cancellationToken);
}