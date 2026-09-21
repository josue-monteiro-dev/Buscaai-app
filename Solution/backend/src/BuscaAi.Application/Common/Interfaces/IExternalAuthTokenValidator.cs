using BuscaAi.Application.Auth;
using BuscaAi.Domain.Enums;

namespace BuscaAi.Application.Common.Interfaces;

public interface IExternalAuthTokenValidator
{
    Task<ExternalAuthUserInfo> ValidateAsync(ExternalLoginProvider provider, string idToken, CancellationToken cancellationToken);
}
