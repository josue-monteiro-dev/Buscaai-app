using MediatR;

namespace BuscaAi.Application.Drivers.Commands.SetDriverAvailability;

public record SetDriverAvailabilityCommand(Guid DriverId, bool IsOnline) : IRequest;
