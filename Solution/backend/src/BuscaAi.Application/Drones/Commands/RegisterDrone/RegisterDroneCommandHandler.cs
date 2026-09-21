using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using MediatR;

namespace BuscaAi.Application.Drones.Commands.RegisterDrone;

public class RegisterDroneCommandHandler(
    IFleetOperatorRepository fleetOperatorRepository,
    IStationRepository stationRepository,
    IDroneRepository droneRepository) : IRequestHandler<RegisterDroneCommand, Guid>
{
    public async Task<Guid> Handle(RegisterDroneCommand request, CancellationToken cancellationToken)
    {
        _ = await fleetOperatorRepository.GetByIdAsync(request.FleetOperatorId, cancellationToken)
            ?? throw new KeyNotFoundException($"Operador de frota '{request.FleetOperatorId}' não encontrado.");

        if (request.CurrentStationId is { } stationId
            && await stationRepository.GetByIdAsync(stationId, cancellationToken) is null)
        {
            throw new KeyNotFoundException($"Estação '{stationId}' não encontrada.");
        }

        var drone = new Drone(request.FleetOperatorId, request.Model, request.MaxPayloadGrams, request.MaxRangeMeters, request.CurrentStationId);
        await droneRepository.AddAsync(drone, cancellationToken);

        return drone.Id;
    }
}
