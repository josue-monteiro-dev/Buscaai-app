using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Constants;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;
using MediatR;

namespace BuscaAi.Application.Offers.Commands.CreateDriverOffer;

public class CreateDriverOfferCommandHandler(
    IDeliveryRequestRepository deliveryRequestRepository,
    IDriverRepository driverRepository,
    IDriverOfferRepository driverOfferRepository) : IRequestHandler<CreateDriverOfferCommand, Guid>
{
    public async Task<Guid> Handle(CreateDriverOfferCommand request, CancellationToken cancellationToken)
    {
        var deliveryRequest = await deliveryRequestRepository.GetByIdAsync(request.DeliveryRequestId, cancellationToken)
            ?? throw new KeyNotFoundException($"Solicitação '{request.DeliveryRequestId}' não encontrada.");

        if (deliveryRequest.DeliveryMode != DeliveryMode.Driver)
        {
            throw new InvalidOperationException("Esta solicitação não aceita propostas de entregador.");
        }

        var driver = await driverRepository.GetByIdAsync(request.DriverId, cancellationToken)
            ?? throw new KeyNotFoundException($"Entregador '{request.DriverId}' não encontrado.");

        if (!driver.IsOnline)
        {
            throw new InvalidOperationException("Entregador precisa estar online para enviar uma proposta.");
        }

        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(DeliveryRules.OfferExpirationMinutes);
        var offer = new DriverOffer(deliveryRequest.Id, driver.Id, request.ProposedPrice, expiresAt);

        await driverOfferRepository.AddAsync(offer, cancellationToken);

        deliveryRequest.MarkReceivingOffers();
        await deliveryRequestRepository.UpdateAsync(deliveryRequest, cancellationToken);

        return offer.Id;
    }
}
