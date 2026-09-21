using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;

namespace BuscaAi.Application.Common.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);
    Task AddAsync(User user, CancellationToken cancellationToken);
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<User?> GetByExternalLoginAsync(ExternalLoginProvider provider, string providerUserId, CancellationToken cancellationToken);
    Task AddExternalLoginAsync(Guid userId, ExternalLoginProvider provider, string providerUserId, CancellationToken cancellationToken);
}
