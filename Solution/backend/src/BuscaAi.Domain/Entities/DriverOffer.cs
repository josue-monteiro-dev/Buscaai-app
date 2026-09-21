using BuscaAi.Domain.Common;
using BuscaAi.Domain.Enums;

namespace BuscaAi.Domain.Entities;

public class DriverOffer : BaseEntity
{
    public Guid DeliveryRequestId { get; private set; }
    public Guid DriverId { get; private set; }
    public decimal ProposedPrice { get; private set; }
    public OfferStatus Status { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }

    private DriverOffer() { }

    public DriverOffer(Guid deliveryRequestId, Guid driverId, decimal proposedPrice, DateTimeOffset expiresAt)
    {
        DeliveryRequestId = deliveryRequestId;
        DriverId = driverId;
        ProposedPrice = proposedPrice;
        ExpiresAt = expiresAt;
        Status = OfferStatus.Pending;
    }

    public void Accept() => Status = OfferStatus.Accepted;

    public void Reject() => Status = OfferStatus.Rejected;

    public void Expire() => Status = OfferStatus.Expired;
}
