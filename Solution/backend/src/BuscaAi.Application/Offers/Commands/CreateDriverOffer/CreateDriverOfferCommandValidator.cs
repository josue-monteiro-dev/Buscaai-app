using FluentValidation;

namespace BuscaAi.Application.Offers.Commands.CreateDriverOffer;

public class CreateDriverOfferCommandValidator : AbstractValidator<CreateDriverOfferCommand>
{
    public CreateDriverOfferCommandValidator()
    {
        RuleFor(x => x.DeliveryRequestId).NotEmpty();
        RuleFor(x => x.DriverId).NotEmpty();
        RuleFor(x => x.ProposedPrice).GreaterThan(0);
    }
}
