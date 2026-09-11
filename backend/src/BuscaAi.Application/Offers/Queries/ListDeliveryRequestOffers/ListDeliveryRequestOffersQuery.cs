using BuscaAi.Domain.Enums;
using MediatR;

namespace BuscaAi.Application.Offers.Queries.ListDeliveryRequestOffers;

public record DeliveryOfferDto(
    Guid Id,
    Guid ProviderId,
    Guid? FleetOperatorId,
    decimal ProposedPrice,
    OfferStatus Status,
    DateTimeOffset ExpiresAt);

public record ListDeliveryRequestOffersQuery(Guid DeliveryRequestId) : IRequest<IReadOnlyList<DeliveryOfferDto>>;
