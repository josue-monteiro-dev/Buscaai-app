using MediatR;

namespace BuscaAi.Application.Offers.Commands.CreateDriverOffer;

public record CreateDriverOfferCommand(Guid DeliveryRequestId, Guid DriverId, decimal ProposedPrice) : IRequest<Guid>;
