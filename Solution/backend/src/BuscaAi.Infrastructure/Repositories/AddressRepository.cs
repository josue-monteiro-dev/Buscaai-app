using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public class AddressRepository(BuscaAiDbContext dbContext) : IAddressRepository
{
    public Task<Address?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => dbContext.Addresses.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
}
