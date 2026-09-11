using MediatR;

namespace BuscaAi.Application.Matching.Queries.FindNearbyProviders;

public record NearbyProviderDto(Guid ProviderId, Guid? FleetOperatorId, double DistanceKm);

public record FindNearbyProvidersQuery(Guid DeliveryRequestId) : IRequest<IReadOnlyList<NearbyProviderDto>>;
