using BuscaAi.Domain.Enums;
using MediatR;

namespace BuscaAi.Application.Drones.Commands.ChangeDroneStatus;

public record ChangeDroneStatusCommand(Guid DroneId, DroneStatus Status) : IRequest;
