using MediatR;

namespace BuscaAi.Application.Offers.Commands.AcceptOffer;

public record AcceptOfferCommand(Guid DeliveryRequestId, Guid OfferId) : IRequest;
