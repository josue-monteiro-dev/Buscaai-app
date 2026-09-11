namespace BuscaAi.Application.Common.Interfaces;

public record NearbyGeoResult(string MemberId, double DistanceKm);

// Abstração sobre Redis GEO usada para localizar entregadores, drones e estações próximos (seção 15 do PRODUCT_SPEC).
public interface IGeoLocationService
{
    Task UpdateLocationAsync(string setKey, string memberId, double latitude, double longitude, CancellationToken cancellationToken);
    Task<IReadOnlyList<NearbyGeoResult>> FindNearbyAsync(string setKey, double latitude, double longitude, double radiusKm, CancellationToken cancellationToken);
    Task RemoveAsync(string setKey, string memberId, CancellationToken cancellationToken);
}
