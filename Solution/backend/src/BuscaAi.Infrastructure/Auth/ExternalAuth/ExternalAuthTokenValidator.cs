using System.IdentityModel.Tokens.Jwt;
using BuscaAi.Application.Auth;
using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Enums;
using Google.Apis.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace BuscaAi.Infrastructure.Auth.ExternalAuth;

// Valida o id_token emitido pelo provedor (fluxo nativo no app mobile) antes de emitir o JWT próprio.
public class ExternalAuthTokenValidator : IExternalAuthTokenValidator
{
    private readonly ExternalAuthOptions _options;
    private readonly ConfigurationManager<OpenIdConnectConfiguration> _microsoftConfigManager;
    private readonly ConfigurationManager<OpenIdConnectConfiguration> _appleConfigManager;

    public ExternalAuthTokenValidator(IOptions<ExternalAuthOptions> options)
    {
        _options = options.Value;

        _microsoftConfigManager = new ConfigurationManager<OpenIdConnectConfiguration>(
            $"https://login.microsoftonline.com/{_options.Microsoft.TenantId}/v2.0/.well-known/openid-configuration",
            new OpenIdConnectConfigurationRetriever());

        _appleConfigManager = new ConfigurationManager<OpenIdConnectConfiguration>(
            "https://appleid.apple.com/.well-known/openid-configuration",
            new OpenIdConnectConfigurationRetriever());
    }

    public Task<ExternalAuthUserInfo> ValidateAsync(ExternalLoginProvider provider, string idToken, CancellationToken cancellationToken)
        => provider switch
        {
            ExternalLoginProvider.Google => ValidateGoogleAsync(idToken),
            ExternalLoginProvider.Microsoft => ValidateOidcAsync(idToken, _microsoftConfigManager, _options.Microsoft.ClientId, cancellationToken),
            ExternalLoginProvider.Apple => ValidateOidcAsync(idToken, _appleConfigManager, _options.Apple.ClientId, cancellationToken),
            _ => throw new UnauthorizedAccessException("Provedor de login externo não suportado.")
        };

    private async Task<ExternalAuthUserInfo> ValidateGoogleAsync(string idToken)
    {
        try
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = [_options.Google.ClientId]
            });

            return new ExternalAuthUserInfo(payload.Subject, payload.Email, payload.Name ?? payload.Email);
        }
        catch (InvalidJwtException ex)
        {
            throw new UnauthorizedAccessException("Token do Google inválido.", ex);
        }
    }

    private static async Task<ExternalAuthUserInfo> ValidateOidcAsync(
        string idToken,
        ConfigurationManager<OpenIdConnectConfiguration> configManager,
        string audience,
        CancellationToken cancellationToken)
    {
        var config = await configManager.GetConfigurationAsync(cancellationToken);

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = config.Issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            IssuerSigningKeys = config.SigningKeys
        };

        try
        {
            var principal = new JwtSecurityTokenHandler().ValidateToken(idToken, validationParameters, out _);

            var subject = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? throw new UnauthorizedAccessException("Token do provedor não contém identificador do usuário.");
            var email = principal.FindFirst(JwtRegisteredClaimNames.Email)?.Value
                ?? principal.FindFirst("preferred_username")?.Value
                ?? throw new UnauthorizedAccessException("Token do provedor não contém e-mail.");
            var name = principal.FindFirst("name")?.Value ?? email;

            return new ExternalAuthUserInfo(subject, email, name);
        }
        catch (SecurityTokenException ex)
        {
            throw new UnauthorizedAccessException("Token do provedor inválido.", ex);
        }
    }
}
