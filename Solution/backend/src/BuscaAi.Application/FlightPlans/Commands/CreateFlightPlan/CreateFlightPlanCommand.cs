using MediatR;

namespace BuscaAi.Application.FlightPlans.Commands.CreateFlightPlan;

public record CreateFlightPlanCommand(Guid DeliveryRequestId, Guid DroneId) : IRequest<Guid>;
