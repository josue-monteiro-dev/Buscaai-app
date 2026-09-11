using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public class DriverRepository(BuscaAiDbContext dbContext) : IDriverRepository
{
    public Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => dbContext.Drivers.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public Task UpdateAsync(Driver driver, CancellationToken cancellationToken)
        => dbContext.SaveChangesAsync(cancellationToken);
}
