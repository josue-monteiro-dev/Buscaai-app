namespace BuscaAi.Domain.Enums;

// Mirrors seção 14 do PRODUCT_SPEC: fluxo unificado para entregador e drone.
public enum DeliveryRequestStatus
{
    Draft,
    SearchingProvider,
    ReceivingOffers,
    ProviderSelected,
    FlightPlanApproved,
    GoingToPickup,
    ArrivedAtPickup,
    ItemPickedUp,
    InTransit,
    ArrivedAtDestination,
    Delivered,
    Cancelled,
    Disputed
}
