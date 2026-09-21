using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public class DriverRepository(BuscaAiDbContext dbContext) : IDriverRepository
{
    public Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => dbContext.Drivers.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public Task<Driver?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        => dbContext.Drivers.FirstOrDefaultAsync(d => d.UserId == userId, cancellationToken);

    public async Task AddAsync(Driver driver, CancellationToken cancellationToken)
    {
        await dbContext.Drivers.AddAsync(driver, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(Driver driver, CancellationToken cancellationToken)
        => dbContext.SaveChangesAsync(cancellationToken);
}
