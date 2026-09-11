using BuscaAi.Domain.Common;
using BuscaAi.Domain.Enums;

namespace BuscaAi.Domain.Entities;

public class FlightPlan : BaseEntity
{
    public Guid DeliveryRequestId { get; private set; }
    public Guid DroneId { get; private set; }
    public string RouteWaypoints { get; private set; } = null!;
    public FlightPlanStatus Status { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }

    private FlightPlan() { }

    public FlightPlan(Guid deliveryRequestId, Guid droneId, string routeWaypoints)
    {
        DeliveryRequestId = deliveryRequestId;
        DroneId = droneId;
        RouteWaypoints = routeWaypoints;
        Status = FlightPlanStatus.PendingApproval;
    }

    public void Approve()
    {
        Status = FlightPlanStatus.Approved;
        ApprovedAt = DateTimeOffset.UtcNow;
    }

    public void Reject() => Status = FlightPlanStatus.Rejected;
}
