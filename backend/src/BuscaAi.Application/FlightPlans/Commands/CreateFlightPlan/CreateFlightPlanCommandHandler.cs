using System.Text.Json;
using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;
using MediatR;

namespace BuscaAi.Application.FlightPlans.Commands.CreateFlightPlan;

// Implementa a validação de plano de voo da seção 16 do PRODUCT_SPEC (zonas de exclusão aérea e clima), somente para a modalidade drone.
public class CreateFlightPlanCommandHandler(
    IDeliveryRequestRepository deliveryRequestRepository,
    IAddressRepository addressRepository,
    IFlightPlanRepository flightPlanRepository,
    IDroneOfferRepository droneOfferRepository,
    IDroneRepository droneRepository,
    INoFlyZoneProvider noFlyZoneProvider,
    IWeatherProvider weatherProvider) : IRequestHandler<CreateFlightPlanCommand, Guid>
{
    public async Task<Guid> Handle(CreateFlightPlanCommand request, CancellationToken cancellationToken)
    {
        var deliveryRequest = await deliveryRequestRepository.GetByIdAsync(request.DeliveryRequestId, cancellationToken)
            ?? throw new KeyNotFoundException($"Solicitação '{request.DeliveryRequestId}' não encontrada.");

        if (deliveryRequest.DeliveryMode != DeliveryMode.Drone)
        {
            throw new InvalidOperationException("Plano de voo só se aplica à modalidade drone.");
        }

        if (deliveryRequest.Status != DeliveryRequestStatus.ProviderSelected)
        {
            throw new InvalidOperationException("É necessário aceitar uma proposta antes de gerar o plano de voo.");
        }

        var selectedOffer = await droneOfferRepository.GetByIdAsync(deliveryRequest.SelectedOfferId!.Value, cancellationToken)
            ?? throw new KeyNotFoundException($"Proposta '{deliveryRequest.SelectedOfferId}' não encontrada.");

        if (selectedOffer.Status != OfferStatus.Accepted || selectedOffer.DroneId != request.DroneId)
        {
            throw new InvalidOperationException("O drone informado deve ser o drone da proposta aceita.");
        }

        var drone = await droneRepository.GetByIdAsync(request.DroneId, cancellationToken)
            ?? throw new KeyNotFoundException($"Drone '{request.DroneId}' não encontrado.");

        if (drone.Status != DroneStatus.Available)
        {
            throw new InvalidOperationException("O drone precisa estar disponível para gerar um plano de voo.");
        }

        var pickupAddress = await addressRepository.GetByIdAsync(deliveryRequest.PickupAddressId, cancellationToken)
            ?? throw new KeyNotFoundException($"Endereço de retirada '{deliveryRequest.PickupAddressId}' não encontrado.");

        var deliveryAddress = await addressRepository.GetByIdAsync(deliveryRequest.DeliveryAddressId, cancellationToken)
            ?? throw new KeyNotFoundException($"Endereço de entrega '{deliveryRequest.DeliveryAddressId}' não encontrado.");

        var waypoints = new List<GeoPoint>
        {
            new(pickupAddress.Latitude, pickupAddress.Longitude),
            new(deliveryAddress.Latitude, deliveryAddress.Longitude)
        };

        var isRouteClear = await noFlyZoneProvider.IsRouteClearAsync(waypoints, cancellationToken);
        var isWeatherSafe = await weatherProvider.IsSafeForFlightAsync(pickupAddress.Latitude, pickupAddress.Longitude, cancellationToken);

        var routeWaypointsJson = JsonSerializer.Serialize(waypoints);
        var flightPlan = new FlightPlan(deliveryRequest.Id, request.DroneId, routeWaypointsJson);

        if (isRouteClear && isWeatherSafe)
        {
            flightPlan.Approve();
            deliveryRequest.ApproveFlightPlan(flightPlan.Id);
            await deliveryRequestRepository.UpdateAsync(deliveryRequest, cancellationToken);
        }
        else
        {
            flightPlan.Reject();
        }

        await flightPlanRepository.AddAsync(flightPlan, cancellationToken);

        return flightPlan.Id;
    }
}
