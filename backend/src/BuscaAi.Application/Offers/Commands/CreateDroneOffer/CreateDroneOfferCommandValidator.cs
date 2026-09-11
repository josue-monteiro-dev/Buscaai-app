using FluentValidation;

namespace BuscaAi.Application.Offers.Commands.CreateDroneOffer;

public class CreateDroneOfferCommandValidator : AbstractValidator<CreateDroneOfferCommand>
{
    public CreateDroneOfferCommandValidator()
    {
        RuleFor(x => x.DeliveryRequestId).NotEmpty();
        RuleFor(x => x.DroneId).NotEmpty();
        RuleFor(x => x.FleetOperatorId).NotEmpty();
        RuleFor(x => x.ProposedPrice).GreaterThan(0);
    }
}
