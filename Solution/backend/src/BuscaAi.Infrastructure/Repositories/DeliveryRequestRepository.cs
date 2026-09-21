using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public class DeliveryRequestRepository(BuscaAiDbContext dbContext) : IDeliveryRequestRepository
{
    public async Task AddAsync(DeliveryRequest deliveryRequest, CancellationToken cancellationToken)
    {
        await dbContext.DeliveryRequests.AddAsync(deliveryRequest, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<DeliveryRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => dbContext.DeliveryRequests.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public Task UpdateAsync(DeliveryRequest deliveryRequest, CancellationToken cancellationToken)
        => dbContext.SaveChangesAsync(cancellationToken);
}
