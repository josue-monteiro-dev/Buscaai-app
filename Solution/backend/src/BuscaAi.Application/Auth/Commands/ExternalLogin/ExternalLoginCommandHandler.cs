using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using MediatR;

namespace BuscaAi.Application.Auth.Commands.ExternalLogin;

public class ExternalLoginCommandHandler(
    IUserRepository userRepository,
    IExternalAuthTokenValidator externalAuthTokenValidator,
    IJwtTokenGenerator jwtTokenGenerator) : IRequestHandler<ExternalLoginCommand, AuthResultDto>
{
    public async Task<AuthResultDto> Handle(ExternalLoginCommand request, CancellationToken cancellationToken)
    {
        var info = await externalAuthTokenValidator.ValidateAsync(request.Provider, request.IdToken, cancellationToken);

        var user = await userRepository.GetByExternalLoginAsync(request.Provider, info.ProviderUserId, cancellationToken);
        if (user is null)
        {
            // Vincula à conta existente com o mesmo e-mail, ou cria uma conta nova sem senha.
            user = await userRepository.GetByEmailAsync(info.Email, cancellationToken);
            if (user is null)
            {
                user = User.CreateExternal(info.Name, info.Email);
                await userRepository.AddAsync(user, cancellationToken);
            }

            await userRepository.AddExternalLoginAsync(user.Id, request.Provider, info.ProviderUserId, cancellationToken);
        }

        var (token, expiresAt) = jwtTokenGenerator.GenerateToken(user);
        return new AuthResultDto(user.Id, user.Name, user.Email, token, expiresAt, user.Role.ToString());
    }
}
