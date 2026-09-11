using FluentValidation;

namespace BuscaAi.Application.FlightPlans.Commands.CreateFlightPlan;

public class CreateFlightPlanCommandValidator : AbstractValidator<CreateFlightPlanCommand>
{
    public CreateFlightPlanCommandValidator()
    {
        RuleFor(x => x.DeliveryRequestId).NotEmpty();
        RuleFor(x => x.DroneId).NotEmpty();
    }
}
