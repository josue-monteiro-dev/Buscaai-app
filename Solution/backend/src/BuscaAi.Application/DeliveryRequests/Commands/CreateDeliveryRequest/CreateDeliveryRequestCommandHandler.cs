using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Services;
using MediatR;

namespace BuscaAi.Application.DeliveryRequests.Commands.CreateDeliveryRequest;

public class CreateDeliveryRequestCommandHandler(
    IAddressRepository addressRepository,
    IDeliveryRequestRepository deliveryRequestRepository,
    IPricingService pricingService) : IRequestHandler<CreateDeliveryRequestCommand, CreateDeliveryRequestResult>
{
    public async Task<CreateDeliveryRequestResult> Handle(CreateDeliveryRequestCommand request, CancellationToken cancellationToken)
    {
        var pickupAddress = await addressRepository.GetByIdAsync(request.PickupAddressId, cancellationToken)
            ?? throw new KeyNotFoundException($"Endereço de retirada '{request.PickupAddressId}' não encontrado.");

        var deliveryAddress = await addressRepository.GetByIdAsync(request.DeliveryAddressId, cancellationToken)
            ?? throw new KeyNotFoundException($"Endereço de entrega '{request.DeliveryAddressId}' não encontrado.");

        var distanceKm = DistanceCalculator.CalculateKm(
            pickupAddress.Latitude, pickupAddress.Longitude,
            deliveryAddress.Latitude, deliveryAddress.Longitude);

        var priceEstimate = pricingService.Calculate(request.DeliveryMode, distanceKm, request.ItemWeightGrams);

        var pickupPin = request.PickupPin ?? PinGenerator.Generate();
        var deliveryPin = request.DeliveryPin ?? PinGenerator.Generate();

        var deliveryRequest = new DeliveryRequest(
            request.CustomerId,
            request.PickupAddressId,
            request.DeliveryAddressId,
            request.ItemDescription,
            request.ItemCategory,
            request.DeliveryMode,
            priceEstimate.SuggestedPrice,
            priceEstimate.MinSuggestedPrice,
            priceEstimate.MaxSuggestedPrice,
            request.ItemWeightGrams,
            request.ItemDimensionsCm,
            request.EstimatedItemValue,
            request.PickupInstructions,
            pickupPin,
            deliveryPin);

        deliveryRequest.MarkSearchingProvider();

        await deliveryRequestRepository.AddAsync(deliveryRequest, cancellationToken);

        return new CreateDeliveryRequestResult(
            deliveryRequest.Id,
            pickupPin,
            deliveryPin);
    }
}
