using FluentValidation;

namespace BuscaAi.Application.Matching.Queries.FindNearbyProviders;

public class FindNearbyProvidersQueryValidator : AbstractValidator<FindNearbyProvidersQuery>
{
    public FindNearbyProvidersQueryValidator()
    {
        RuleFor(x => x.DeliveryRequestId).NotEmpty();
    }
}
