using BuscaAi.Application.Common;
using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Enums;
using MediatR;

namespace BuscaAi.Application.Drones.Commands.UpdateDroneTelemetry;

public class UpdateDroneTelemetryCommandHandler(
    IDroneRepository droneRepository,
    IGeoLocationService geoLocationService,
    IOperationsRealtimeNotifier operationsRealtimeNotifier) : IRequestHandler<UpdateDroneTelemetryCommand>
{
    public async Task Handle(UpdateDroneTelemetryCommand request, CancellationToken cancellationToken)
    {
        var drone = await droneRepository.GetByIdAsync(request.DroneId, cancellationToken)
            ?? throw new KeyNotFoundException($"Drone '{request.DroneId}' não encontrado.");

        drone.UpdateTelemetry(request.Latitude, request.Longitude, request.BatteryPercentage);
        await droneRepository.UpdateAsync(drone, cancellationToken);

        if (drone.Status == DroneStatus.Available)
        {
            await geoLocationService.UpdateLocationAsync(GeoSetKeys.Drones, drone.Id.ToString(), request.Latitude, request.Longitude, cancellationToken);
        }

        await operationsRealtimeNotifier.PublishDroneTelemetryUpdatedAsync(
            drone.Id,
            request.Latitude,
            request.Longitude,
            request.BatteryPercentage,
            drone.Status,
            cancellationToken);
    }
}
