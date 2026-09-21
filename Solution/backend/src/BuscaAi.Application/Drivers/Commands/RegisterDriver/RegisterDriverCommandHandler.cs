using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using MediatR;

namespace BuscaAi.Application.Drivers.Commands.RegisterDriver;

public class RegisterDriverCommandHandler(
    IUserRepository userRepository,
    IDriverRepository driverRepository) : IRequestHandler<RegisterDriverCommand, Guid>
{
    public async Task<Guid> Handle(RegisterDriverCommand request, CancellationToken cancellationToken)
    {
        if (await driverRepository.GetByUserIdAsync(request.UserId, cancellationToken) is not null)
        {
            throw new InvalidOperationException("Este usuario ja possui um cadastro de entregador.");
        }

        if (!await userRepository.ExistsByIdAsync(request.UserId, cancellationToken))
        {
            throw new KeyNotFoundException($"Usuário '{request.UserId}' não encontrado.");
        }

        var driver = new Driver(request.UserId, request.DocumentNumber, request.VehicleType);
        await driverRepository.AddAsync(driver, cancellationToken);

        return driver.Id;
    }
}
