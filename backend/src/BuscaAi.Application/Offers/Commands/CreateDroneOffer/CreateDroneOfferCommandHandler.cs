using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Constants;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;
using BuscaAi.Domain.Services;
using MediatR;

namespace BuscaAi.Application.Offers.Commands.CreateDroneOffer;

public class CreateDroneOfferCommandHandler(
    IDeliveryRequestRepository deliveryRequestRepository,
    IDroneRepository droneRepository,
    IFleetOperatorRepository fleetOperatorRepository,
    IAddressRepository addressRepository,
    IDroneOfferRepository droneOfferRepository) : IRequestHandler<CreateDroneOfferCommand, Guid>
{
    public async Task<Guid> Handle(CreateDroneOfferCommand request, CancellationToken cancellationToken)
    {
        var deliveryRequest = await deliveryRequestRepository.GetByIdAsync(request.DeliveryRequestId, cancellationToken)
            ?? throw new KeyNotFoundException($"Solicitação '{request.DeliveryRequestId}' não encontrada.");

        if (deliveryRequest.DeliveryMode != DeliveryMode.Drone)
        {
            throw new InvalidOperationException("Esta solicitação não aceita propostas de drone.");
        }

        var fleetOperator = await fleetOperatorRepository.GetByIdAsync(request.FleetOperatorId, cancellationToken)
            ?? throw new KeyNotFoundException($"Operador de frota '{request.FleetOperatorId}' não encontrado.");

        if (!fleetOperator.IsActive)
        {
            throw new InvalidOperationException("Operador de frota inativo não pode enviar propostas.");
        }

        var drone = await droneRepository.GetByIdAsync(request.DroneId, cancellationToken)
            ?? throw new KeyNotFoundException($"Drone '{request.DroneId}' não encontrado.");

        if (drone.FleetOperatorId != fleetOperator.Id)
        {
            throw new InvalidOperationException("Drone não pertence ao operador de frota informado.");
        }

        if (drone.Status != DroneStatus.Available)
        {
            throw new InvalidOperationException("Drone precisa estar disponível para enviar uma proposta.");
        }

        if (deliveryRequest.ItemWeightGrams is int itemWeightGrams && !drone.CanCarry(itemWeightGrams))
        {
            throw new InvalidOperationException("Drone não suporta o peso do item.");
        }

        var pickupAddress = await addressRepository.GetByIdAsync(deliveryRequest.PickupAddressId, cancellationToken)
            ?? throw new KeyNotFoundException($"Endereço de retirada '{deliveryRequest.PickupAddressId}' não encontrado.");

        var deliveryAddress = await addressRepository.GetByIdAsync(deliveryRequest.DeliveryAddressId, cancellationToken)
            ?? throw new KeyNotFoundException($"Endereço de entrega '{deliveryRequest.DeliveryAddressId}' não encontrado.");

        if (!DroneRangeCalculator.HasSufficientRange(drone, pickupAddress.Latitude, pickupAddress.Longitude, deliveryAddress.Latitude, deliveryAddress.Longitude))
        {
            throw new InvalidOperationException("Drone não possui autonomia suficiente para o trajeto completo.");
        }

        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(DeliveryRules.OfferExpirationMinutes);
        var offer = new DroneOffer(deliveryRequest.Id, drone.Id, fleetOperator.Id, request.ProposedPrice, expiresAt);

        await droneOfferRepository.AddAsync(offer, cancellationToken);

        deliveryRequest.MarkReceivingOffers();
        await deliveryRequestRepository.UpdateAsync(deliveryRequest, cancellationToken);

        return offer.Id;
    }
}
