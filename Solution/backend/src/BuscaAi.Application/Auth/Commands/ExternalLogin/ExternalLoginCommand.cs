using BuscaAi.Domain.Enums;
using MediatR;

namespace BuscaAi.Application.Auth.Commands.ExternalLogin;

public record ExternalLoginCommand(ExternalLoginProvider Provider, string IdToken) : IRequest<AuthResultDto>;
