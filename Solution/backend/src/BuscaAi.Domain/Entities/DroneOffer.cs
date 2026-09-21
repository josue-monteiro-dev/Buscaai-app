using BuscaAi.Domain.Common;
using BuscaAi.Domain.Enums;

namespace BuscaAi.Domain.Entities;

public class DroneOffer : BaseEntity
{
    public Guid DeliveryRequestId { get; private set; }
    public Guid DroneId { get; private set; }
    public Guid FleetOperatorId { get; private set; }
    public decimal ProposedPrice { get; private set; }
    public OfferStatus Status { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }

    private DroneOffer() { }

    public DroneOffer(Guid deliveryRequestId, Guid droneId, Guid fleetOperatorId, decimal proposedPrice, DateTimeOffset expiresAt)
    {
        DeliveryRequestId = deliveryRequestId;
        DroneId = droneId;
        FleetOperatorId = fleetOperatorId;
        ProposedPrice = proposedPrice;
        ExpiresAt = expiresAt;
        Status = OfferStatus.Pending;
    }

    public void Accept() => Status = OfferStatus.Accepted;

    public void Reject() => Status = OfferStatus.Rejected;

    public void Expire() => Status = OfferStatus.Expired;
}
