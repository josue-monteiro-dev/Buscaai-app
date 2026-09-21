using FluentValidation;

namespace BuscaAi.Application.Offers.Queries.ListDeliveryRequestOffers;

public class ListDeliveryRequestOffersQueryValidator : AbstractValidator<ListDeliveryRequestOffersQuery>
{
    public ListDeliveryRequestOffersQueryValidator()
    {
        RuleFor(x => x.DeliveryRequestId).NotEmpty();
    }
}
