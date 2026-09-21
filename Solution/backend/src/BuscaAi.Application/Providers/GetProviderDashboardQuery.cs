using BuscaAi.Application.Common.Interfaces;
using MediatR;

namespace BuscaAi.Application.Providers;

public record DriverProfileDto(Guid Id, string VehicleType, bool IsOnline, double? Latitude, double? Longitude);
public record ProviderOpportunityDto(Guid DeliveryRequestId, string ItemDescription, string ItemCategory,
    int? ItemWeightGrams, string PickupCity, string DeliveryCity, double DistanceToPickupKm,
    decimal SuggestedPrice, decimal MinSuggestedPrice, decimal MaxSuggestedPrice,
    Guid? CurrentOfferId, decimal? CurrentOfferPrice, DateTimeOffset? CurrentOfferExpiresAt);
public record ProviderDeliveryDto(Guid DeliveryRequestId, string ItemDescription, string Status,
    string PickupAddress, string DeliveryAddress, string? PickupInstructions, decimal AcceptedPrice);
public record ProviderDashboardDto(DriverProfileDto? Driver,
    IReadOnlyList<ProviderOpportunityDto> Opportunities, IReadOnlyList<ProviderDeliveryDto> ActiveDeliveries);

public record GetProviderDashboardQuery(Guid UserId) : IRequest<ProviderDashboardDto>;

public sealed class GetProviderDashboardQueryHandler(IProviderReadRepository repository)
    : IRequestHandler<GetProviderDashboardQuery, ProviderDashboardDto>
{
    public Task<ProviderDashboardDto> Handle(GetProviderDashboardQuery request, CancellationToken cancellationToken)
        => repository.GetDashboardAsync(request.UserId, cancellationToken);
}
