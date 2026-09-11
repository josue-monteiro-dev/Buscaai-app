using BuscaAi.Domain.Enums;
using MediatR;

namespace BuscaAi.Application.DeliveryRequests.Commands.CreateDeliveryRequest;

public record CreateDeliveryRequestResult(Guid Id, string PickupPin, string DeliveryPin);

public record CreateDeliveryRequestCommand(
    Guid CustomerId,
    Guid PickupAddressId,
    Guid DeliveryAddressId,
    string ItemDescription,
    ItemCategory ItemCategory,
    DeliveryMode DeliveryMode,
    int? ItemWeightGrams = null,
    string? ItemDimensionsCm = null,
    decimal? EstimatedItemValue = null,
    string? PickupInstructions = null,
    string? PickupPin = null,
    string? DeliveryPin = null) : IRequest<CreateDeliveryRequestResult>;
