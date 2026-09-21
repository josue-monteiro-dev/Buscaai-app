namespace BuscaAi.Application.Auth;

public record AuthResultDto(Guid UserId, string Name, string Email, string Token, DateTimeOffset ExpiresAt, string Role);
