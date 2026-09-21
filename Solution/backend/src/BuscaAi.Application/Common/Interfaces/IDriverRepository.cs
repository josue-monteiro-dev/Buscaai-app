using BuscaAi.Domain.Entities;

namespace BuscaAi.Application.Common.Interfaces;

public interface IDriverRepository
{
    Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Driver?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task AddAsync(Driver driver, CancellationToken cancellationToken);
    Task UpdateAsync(Driver driver, CancellationToken cancellationToken);
}
