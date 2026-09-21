using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public class DriverOfferRepository(BuscaAiDbContext dbContext) : IDriverOfferRepository
{
    public async Task AddAsync(DriverOffer offer, CancellationToken cancellationToken)
    {
        await dbContext.DriverOffers.AddAsync(offer, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<DriverOffer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => dbContext.DriverOffers.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<IReadOnlyList<DriverOffer>> ListByDeliveryRequestIdAsync(Guid deliveryRequestId, CancellationToken cancellationToken)
        => await dbContext.DriverOffers.Where(o => o.DeliveryRequestId == deliveryRequestId).ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken)
        => dbContext.SaveChangesAsync(cancellationToken);
}
