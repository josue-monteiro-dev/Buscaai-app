using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Enums;
using MediatR;

namespace BuscaAi.Application.Offers.Queries.ListDeliveryRequestOffers;

public class ListDeliveryRequestOffersQueryHandler(
    IDeliveryRequestRepository deliveryRequestRepository,
    IDriverOfferRepository driverOfferRepository,
    IDroneOfferRepository droneOfferRepository) : IRequestHandler<ListDeliveryRequestOffersQuery, IReadOnlyList<DeliveryOfferDto>>
{
    public async Task<IReadOnlyList<DeliveryOfferDto>> Handle(ListDeliveryRequestOffersQuery request, CancellationToken cancellationToken)
    {
        var deliveryRequest = await deliveryRequestRepository.GetByIdAsync(request.DeliveryRequestId, cancellationToken)
            ?? throw new KeyNotFoundException($"Solicitação '{request.DeliveryRequestId}' não encontrada.");

        var now = DateTimeOffset.UtcNow;
        return deliveryRequest.DeliveryMode == DeliveryMode.Driver
            ? (await driverOfferRepository.ListByDeliveryRequestIdAsync(deliveryRequest.Id, cancellationToken))
                .Select(offer => new DeliveryOfferDto(
                    offer.Id,
                    offer.DriverId,
                    null,
                    offer.ProposedPrice,
                    GetEffectiveStatus(offer.Status, offer.ExpiresAt, now),
                    offer.ExpiresAt))
                .OrderBy(offer => offer.ProposedPrice)
                .ToList()
            : (await droneOfferRepository.ListByDeliveryRequestIdAsync(deliveryRequest.Id, cancellationToken))
                .Select(offer => new DeliveryOfferDto(
                    offer.Id,
                    offer.DroneId,
                    offer.FleetOperatorId,
                    offer.ProposedPrice,
                    GetEffectiveStatus(offer.Status, offer.ExpiresAt, now),
                    offer.ExpiresAt))
                .OrderBy(offer => offer.ProposedPrice)
                .ToList();
    }

    private static OfferStatus GetEffectiveStatus(OfferStatus status, DateTimeOffset expiresAt, DateTimeOffset now)
        => status == OfferStatus.Pending && expiresAt <= now ? OfferStatus.Expired : status;
}
