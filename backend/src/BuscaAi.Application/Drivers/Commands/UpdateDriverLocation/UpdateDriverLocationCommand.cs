using MediatR;

namespace BuscaAi.Application.Drivers.Commands.UpdateDriverLocation;

public record UpdateDriverLocationCommand(Guid DriverId, double Latitude, double Longitude) : IRequest;
