using BuscaAi.Application.Auth.Commands.ExternalLogin;
using BuscaAi.Application.Auth.Commands.Login;
using BuscaAi.Application.Auth.Commands.Register;
using BuscaAi.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuscaAi.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/auth")]
public class AuthController(ISender sender) : ControllerBase
{
    [HttpGet("external/google/config")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetGoogleAuthConfig([FromServices] IConfiguration configuration)
    {
        var clientId = configuration["ExternalAuth:Google:ClientId"];
        if (string.IsNullOrWhiteSpace(clientId) || clientId.StartsWith("CHANGE_ME", StringComparison.OrdinalIgnoreCase))
        {
            return NotFound(new { title = "Configuração não encontrada", errors = new[] { "Google ClientId não configurado." } });
        }

        return Ok(new { clientId });
    }

    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RegisterCommand(request.Name, request.Email, request.Password, request.Phone), cancellationToken);
        return CreatedAtAction(nameof(Register), new { id = result.UserId }, result);
    }

    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LoginCommand(request.Email, request.Password), cancellationToken);
        return Ok(result);
    }

    /// <summary>Autentica com um id_token obtido pelo app (fluxo nativo) junto ao provedor: google, microsoft ou apple.</summary>
    [HttpPost("external/{provider}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ExternalLogin(string provider, ExternalLoginRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<ExternalLoginProvider>(provider, ignoreCase: true, out var parsedProvider))
        {
            return BadRequest(new { title = "Erro de validação", errors = new[] { $"Provedor '{provider}' não suportado. Use google, microsoft ou apple." } });
        }

        var result = await sender.Send(new ExternalLoginCommand(parsedProvider, request.IdToken), cancellationToken);
        return Ok(result);
    }
}

public record RegisterRequest(string Name, string Email, string Password, string? Phone);

public record LoginRequest(string Email, string Password);

public record ExternalLoginRequest(string IdToken);
