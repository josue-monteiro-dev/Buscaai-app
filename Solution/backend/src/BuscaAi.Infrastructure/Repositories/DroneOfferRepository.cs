using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public class DroneOfferRepository(BuscaAiDbContext dbContext) : IDroneOfferRepository
{
    public async Task AddAsync(DroneOffer offer, CancellationToken cancellationToken)
    {
        await dbContext.DroneOffers.AddAsync(offer, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<DroneOffer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => dbContext.DroneOffers.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<IReadOnlyList<DroneOffer>> ListByDeliveryRequestIdAsync(Guid deliveryRequestId, CancellationToken cancellationToken)
        => await dbContext.DroneOffers.Where(o => o.DeliveryRequestId == deliveryRequestId).ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken)
        => dbContext.SaveChangesAsync(cancellationToken);
}
