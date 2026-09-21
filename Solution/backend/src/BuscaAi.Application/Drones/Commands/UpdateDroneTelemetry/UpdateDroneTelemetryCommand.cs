using MediatR;

namespace BuscaAi.Application.Drones.Commands.UpdateDroneTelemetry;

public record UpdateDroneTelemetryCommand(Guid DroneId, double Latitude, double Longitude, int BatteryPercentage) : IRequest;
