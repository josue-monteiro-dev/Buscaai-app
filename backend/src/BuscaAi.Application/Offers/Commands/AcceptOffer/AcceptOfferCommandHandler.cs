using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Enums;
using MediatR;

namespace BuscaAi.Application.Offers.Commands.AcceptOffer;

public class AcceptOfferCommandHandler(
    IDeliveryRequestRepository deliveryRequestRepository,
    IDriverOfferRepository driverOfferRepository,
    IDroneOfferRepository droneOfferRepository) : IRequestHandler<AcceptOfferCommand>
{
    public async Task Handle(AcceptOfferCommand request, CancellationToken cancellationToken)
    {
        var deliveryRequest = await deliveryRequestRepository.GetByIdAsync(request.DeliveryRequestId, cancellationToken)
            ?? throw new KeyNotFoundException($"Solicitação '{request.DeliveryRequestId}' não encontrada.");

        if (deliveryRequest.DeliveryMode == DeliveryMode.Driver)
        {
            var offers = await driverOfferRepository.ListByDeliveryRequestIdAsync(deliveryRequest.Id, cancellationToken);
            var target = offers.FirstOrDefault(o => o.Id == request.OfferId)
                ?? throw new KeyNotFoundException($"Proposta '{request.OfferId}' não encontrada.");

            if (target.Status != OfferStatus.Pending)
            {
                throw new InvalidOperationException("Proposta não está mais disponível para aceite.");
            }

            if (target.ExpiresAt <= DateTimeOffset.UtcNow)
            {
                target.Expire();
                await driverOfferRepository.SaveChangesAsync(cancellationToken);
                throw new InvalidOperationException("A proposta expirou e não pode mais ser aceita.");
            }

            target.Accept();
            foreach (var other in offers.Where(o => o.Id != target.Id && o.Status == OfferStatus.Pending))
            {
                other.Reject();
            }

            await driverOfferRepository.SaveChangesAsync(cancellationToken);
        }
        else
        {
            var offers = await droneOfferRepository.ListByDeliveryRequestIdAsync(deliveryRequest.Id, cancellationToken);
            var target = offers.FirstOrDefault(o => o.Id == request.OfferId)
                ?? throw new KeyNotFoundException($"Proposta '{request.OfferId}' não encontrada.");

            if (target.Status != OfferStatus.Pending)
            {
                throw new InvalidOperationException("Proposta não está mais disponível para aceite.");
            }

            if (target.ExpiresAt <= DateTimeOffset.UtcNow)
            {
                target.Expire();
                await droneOfferRepository.SaveChangesAsync(cancellationToken);
                throw new InvalidOperationException("A proposta expirou e não pode mais ser aceita.");
            }

            target.Accept();
            foreach (var other in offers.Where(o => o.Id != target.Id && o.Status == OfferStatus.Pending))
            {
                other.Reject();
            }

            await droneOfferRepository.SaveChangesAsync(cancellationToken);
        }

        deliveryRequest.SelectOffer(request.OfferId);
        await deliveryRequestRepository.UpdateAsync(deliveryRequest, cancellationToken);
    }
}
