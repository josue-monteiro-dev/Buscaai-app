using BuscaAi.Application.Common.Interfaces;
using MediatR;

namespace BuscaAi.Application.Auth.Commands.Login;

public class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator) : IRequestHandler<LoginCommand, AuthResultDto>
{
    public async Task<AuthResultDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user?.PasswordHash is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("E-mail ou senha inválidos.");
        }

        var (token, expiresAt) = jwtTokenGenerator.GenerateToken(user);
        return new AuthResultDto(user.Id, user.Name, user.Email, token, expiresAt, user.Role.ToString());
    }
}
