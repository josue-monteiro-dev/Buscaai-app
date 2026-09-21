using MediatR;

namespace BuscaAi.Application.Drones.Commands.RegisterDrone;

public record RegisterDroneCommand(
    Guid FleetOperatorId,
    string Model,
    int MaxPayloadGrams,
    int MaxRangeMeters,
    Guid? CurrentStationId) : IRequest<Guid>;
