using FluentValidation;

namespace BuscaAi.Application.Offers.Commands.AcceptOffer;

public class AcceptOfferCommandValidator : AbstractValidator<AcceptOfferCommand>
{
    public AcceptOfferCommandValidator()
    {
        RuleFor(x => x.DeliveryRequestId).NotEmpty();
        RuleFor(x => x.OfferId).NotEmpty();
    }
}
