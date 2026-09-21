using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using MediatR;

namespace BuscaAi.Application.Auth.Commands.Register;

public class RegisterCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator) : IRequestHandler<RegisterCommand, AuthResultDto>
{
    public async Task<AuthResultDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
        {
            throw new InvalidOperationException($"Já existe um usuário cadastrado com o e-mail '{request.Email}'.");
        }

        var passwordHash = passwordHasher.Hash(request.Password);
        var user = new User(request.Name, request.Email, passwordHash, request.Phone);
        await userRepository.AddAsync(user, cancellationToken);

        var (token, expiresAt) = jwtTokenGenerator.GenerateToken(user);
        return new AuthResultDto(user.Id, user.Name, user.Email, token, expiresAt, user.Role.ToString());
    }
}
