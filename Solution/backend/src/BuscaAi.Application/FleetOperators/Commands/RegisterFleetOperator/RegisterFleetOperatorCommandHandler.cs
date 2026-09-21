using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using MediatR;

namespace BuscaAi.Application.FleetOperators.Commands.RegisterFleetOperator;

public class RegisterFleetOperatorCommandHandler(IFleetOperatorRepository fleetOperatorRepository, IUserRepository userRepository)
    : IRequestHandler<RegisterFleetOperatorCommand, Guid>
{
    public async Task<Guid> Handle(RegisterFleetOperatorCommand request, CancellationToken cancellationToken)
    {
        if (!await userRepository.ExistsByIdAsync(request.UserId, cancellationToken))
            throw new KeyNotFoundException("Usuario nao encontrado.");
        var fleetOperator = new FleetOperator(request.Name, request.LicenseNumber, request.UserId);
        await fleetOperatorRepository.AddAsync(fleetOperator, cancellationToken);

        return fleetOperator.Id;
    }
}
