using MediatR;

namespace BuscaAi.Application.FleetOperators.Commands.RegisterFleetOperator;

public record RegisterFleetOperatorCommand(string Name, string LicenseNumber, Guid UserId) : IRequest<Guid>;
