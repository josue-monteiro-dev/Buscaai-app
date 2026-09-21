using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public class UserRepository(BuscaAiDbContext dbContext) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        => dbContext.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
        => dbContext.Users.AnyAsync(u => u.Email == email, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        await dbContext.Users.AddAsync(user, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken)
        => dbContext.Users.AnyAsync(u => u.Id == id, cancellationToken);

    public async Task<User?> GetByExternalLoginAsync(ExternalLoginProvider provider, string providerUserId, CancellationToken cancellationToken)
    {
        var userId = await dbContext.ExternalLogins
            .Where(x => x.Provider == provider && x.ProviderUserId == providerUserId)
            .Select(x => x.UserId)
            .FirstOrDefaultAsync(cancellationToken);

        return userId == default
            ? null
            : await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
    }

    public async Task AddExternalLoginAsync(Guid userId, ExternalLoginProvider provider, string providerUserId, CancellationToken cancellationToken)
    {
        await dbContext.ExternalLogins.AddAsync(new ExternalLogin(userId, provider, providerUserId), cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
