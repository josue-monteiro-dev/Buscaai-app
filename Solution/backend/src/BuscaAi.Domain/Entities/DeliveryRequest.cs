using BuscaAi.Domain.Common;
using BuscaAi.Domain.Enums;
using System.Security.Cryptography;
using System.Text;

namespace BuscaAi.Domain.Entities;

public class DeliveryRequest : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public Guid PickupAddressId { get; private set; }
    public Guid DeliveryAddressId { get; private set; }
    public string ItemDescription { get; private set; } = null!;
    public ItemCategory ItemCategory { get; private set; }
    public int? ItemWeightGrams { get; private set; }
    public string? ItemDimensionsCm { get; private set; }
    public decimal? EstimatedItemValue { get; private set; }
    public string? PickupInstructions { get; private set; }
    public DeliveryMode DeliveryMode { get; private set; }
    public decimal SuggestedPrice { get; private set; }
    public decimal MinSuggestedPrice { get; private set; }
    public decimal MaxSuggestedPrice { get; private set; }
    public DeliveryRequestStatus Status { get; private set; }
    public Guid? SelectedOfferId { get; private set; }
    public Guid? FlightPlanId { get; private set; }
    public DateTimeOffset? ExpiresAt { get; private set; }
    public string? PickupPinHash { get; private set; }
    public string? DeliveryPinHash { get; private set; }

    private DeliveryRequest() { }

    public DeliveryRequest(
        Guid customerId,
        Guid pickupAddressId,
        Guid deliveryAddressId,
        string itemDescription,
        ItemCategory itemCategory,
        DeliveryMode deliveryMode,
        decimal suggestedPrice,
        decimal minSuggestedPrice,
        decimal maxSuggestedPrice,
        int? itemWeightGrams = null,
        string? itemDimensionsCm = null,
        decimal? estimatedItemValue = null,
        string? pickupInstructions = null,
        string? pickupPin = null,
        string? deliveryPin = null)
    {
        // Peso é obrigatório apenas na modalidade drone (ver seção 8 do PRODUCT_SPEC).
        if (deliveryMode == DeliveryMode.Drone && itemWeightGrams is null)
        {
            throw new ArgumentException("ItemWeightGrams é obrigatório para solicitações via drone.", nameof(itemWeightGrams));
        }

        CustomerId = customerId;
        PickupAddressId = pickupAddressId;
        DeliveryAddressId = deliveryAddressId;
        ItemDescription = itemDescription;
        ItemCategory = itemCategory;
        DeliveryMode = deliveryMode;
        SuggestedPrice = suggestedPrice;
        MinSuggestedPrice = minSuggestedPrice;
        MaxSuggestedPrice = maxSuggestedPrice;
        ItemWeightGrams = itemWeightGrams;
        ItemDimensionsCm = itemDimensionsCm;
        EstimatedItemValue = estimatedItemValue;
        PickupInstructions = pickupInstructions;
        PickupPinHash = HashPin(pickupPin ?? GeneratePin());
        DeliveryPinHash = HashPin(deliveryPin ?? GeneratePin());
        Status = DeliveryRequestStatus.Draft;
    }

    public void MarkSearchingProvider()
    {
        EnsureStatus(DeliveryRequestStatus.Draft);
        Status = DeliveryRequestStatus.SearchingProvider;
    }

    public void MarkReceivingOffers()
    {
        if (Status is not (DeliveryRequestStatus.Draft or DeliveryRequestStatus.SearchingProvider))
        {
            throw new InvalidOperationException($"A solicitação precisa estar em '{DeliveryRequestStatus.SearchingProvider}' para receber propostas.");
        }

        Status = DeliveryRequestStatus.ReceivingOffers;
    }

    public void SelectOffer(Guid offerId)
    {
        if (Status is not (DeliveryRequestStatus.SearchingProvider or DeliveryRequestStatus.ReceivingOffers))
        {
            throw new InvalidOperationException("Só é possível selecionar uma proposta enquanto a solicitação estiver buscando propostas.");
        }

        SelectedOfferId = offerId;
        Status = DeliveryRequestStatus.ProviderSelected;
    }

    public void ApproveFlightPlan(Guid flightPlanId)
    {
        if (DeliveryMode != DeliveryMode.Drone)
        {
            throw new InvalidOperationException("Plano de voo só se aplica à modalidade drone.");
        }

        FlightPlanId = flightPlanId;
        Status = DeliveryRequestStatus.FlightPlanApproved;
    }

    public void StartPickup()
    {
        var expectedStatus = DeliveryMode == DeliveryMode.Drone
            ? DeliveryRequestStatus.FlightPlanApproved
            : DeliveryRequestStatus.ProviderSelected;

        EnsureStatus(expectedStatus);
        Status = DeliveryRequestStatus.GoingToPickup;
    }

    public void MarkArrivedAtPickup()
    {
        EnsureStatus(DeliveryRequestStatus.GoingToPickup);
        Status = DeliveryRequestStatus.ArrivedAtPickup;
    }

    public void ConfirmPickup(string pin)
    {
        EnsureStatus(DeliveryRequestStatus.ArrivedAtPickup);
        EnsurePin(pin, PickupPinHash, "PIN de retirada inválido.");
        Status = DeliveryRequestStatus.ItemPickedUp;
    }

    public void StartTransit()
    {
        EnsureStatus(DeliveryRequestStatus.ItemPickedUp);
        Status = DeliveryRequestStatus.InTransit;
    }

    public void MarkArrivedAtDestination()
    {
        EnsureStatus(DeliveryRequestStatus.InTransit);
        Status = DeliveryRequestStatus.ArrivedAtDestination;
    }

    public void ConfirmDelivery(string pin)
    {
        EnsureStatus(DeliveryRequestStatus.ArrivedAtDestination);
        EnsurePin(pin, DeliveryPinHash, "PIN de entrega inválido.");
        Status = DeliveryRequestStatus.Delivered;
    }

    private void EnsureStatus(DeliveryRequestStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new InvalidOperationException($"A solicitação precisa estar em '{expectedStatus}' para executar esta operação.");
        }
    }

    private static void EnsurePin(string pin, string? expectedHash, string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(pin) || string.IsNullOrWhiteSpace(expectedHash) || !CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString(HashPin(pin)), Convert.FromHexString(expectedHash)))
        {
            throw new InvalidOperationException(errorMessage);
        }
    }

    private static string HashPin(string pin)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(pin)));

    private static string GeneratePin()
        => RandomNumberGenerator.GetInt32(0, 10_000).ToString("D4");
}
