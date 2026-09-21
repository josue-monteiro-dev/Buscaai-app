using MediatR;

namespace BuscaAi.Application.Auth.Commands.Register;

public record RegisterCommand(string Name, string Email, string Password, string? Phone) : IRequest<AuthResultDto>;
