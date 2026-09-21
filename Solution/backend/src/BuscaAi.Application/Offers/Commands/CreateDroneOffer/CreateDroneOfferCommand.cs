using MediatR;

namespace BuscaAi.Application.Offers.Commands.CreateDroneOffer;

public record CreateDroneOfferCommand(Guid DeliveryRequestId, Guid DroneId, Guid FleetOperatorId, decimal ProposedPrice) : IRequest<Guid>;
