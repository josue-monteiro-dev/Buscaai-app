using BuscaAi.Application.Common;
using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Enums;
using MediatR;

namespace BuscaAi.Application.Drones.Commands.ChangeDroneStatus;

public class ChangeDroneStatusCommandHandler(
    IDroneRepository droneRepository,
    IGeoLocationService geoLocationService) : IRequestHandler<ChangeDroneStatusCommand>
{
    public async Task Handle(ChangeDroneStatusCommand request, CancellationToken cancellationToken)
    {
        var drone = await droneRepository.GetByIdAsync(request.DroneId, cancellationToken)
            ?? throw new KeyNotFoundException($"Drone '{request.DroneId}' não encontrado.");

        drone.ChangeStatus(request.Status);
        await droneRepository.UpdateAsync(drone, cancellationToken);

        if (request.Status == DroneStatus.Available && drone.LastLatitude is double latitude && drone.LastLongitude is double longitude)
        {
            await geoLocationService.UpdateLocationAsync(GeoSetKeys.Drones, drone.Id.ToString(), latitude, longitude, cancellationToken);
        }
        else
        {
            await geoLocationService.RemoveAsync(GeoSetKeys.Drones, drone.Id.ToString(), cancellationToken);
        }
    }
}
