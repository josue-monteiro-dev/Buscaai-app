using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Application.Operations;
using BuscaAi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BuscaAi.Infrastructure.Repositories;

public sealed class OperationsReadRepository(BuscaAiDbContext dbContext) : IOperationsReadRepository
{
    public async Task<IReadOnlyList<OperationRequestDto>> ListRecentAsync(CancellationToken cancellationToken)
    {
        var requests = await (
            from request in dbContext.DeliveryRequests.AsNoTracking()
            join pickup in dbContext.Addresses on request.PickupAddressId equals pickup.Id
            join destination in dbContext.Addresses on request.DeliveryAddressId equals destination.Id
            orderby request.CreatedAt descending, request.Id descending
            select new
            {
                request.Id, request.ItemDescription, PickupCity = pickup.City,
                DeliveryCity = destination.City, request.DeliveryMode, request.Status, request.CreatedAt
            })
            .Take(50)
            .ToListAsync(cancellationToken);

        return requests.Select(request => new OperationRequestDto(
            request.Id, request.ItemDescription, request.PickupCity, request.DeliveryCity,
            request.DeliveryMode.ToString(), request.Status.ToString(), request.CreatedAt)).ToList();
    }
}
