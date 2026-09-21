using MediatR;

namespace BuscaAi.Application.Drivers.Commands.RegisterDriver;

public record RegisterDriverCommand(Guid UserId, string DocumentNumber, string VehicleType) : IRequest<Guid>;
