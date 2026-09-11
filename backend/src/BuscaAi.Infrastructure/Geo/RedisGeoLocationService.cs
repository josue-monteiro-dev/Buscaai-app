using BuscaAi.Application.Common.Interfaces;
using StackExchange.Redis;

namespace BuscaAi.Infrastructure.Geo;

public class RedisGeoLocationService(IConnectionMultiplexer connectionMultiplexer) : IGeoLocationService
{
    private IDatabase Database => connectionMultiplexer.GetDatabase();

    public Task UpdateLocationAsync(string setKey, string memberId, double latitude, double longitude, CancellationToken cancellationToken)
        => Database.GeoAddAsync(setKey, longitude, latitude, memberId);

    public async Task<IReadOnlyList<NearbyGeoResult>> FindNearbyAsync(string setKey, double latitude, double longitude, double radiusKm, CancellationToken cancellationToken)
    {
        var results = await Database.GeoSearchAsync(
            setKey,
            longitude,
            latitude,
            new GeoSearchCircle(radiusKm, GeoUnit.Kilometers),
            options: GeoRadiusOptions.WithDistance);

        return results
            .Where(r => r.Distance.HasValue)
            .Select(r => new NearbyGeoResult(r.Member.ToString(), r.Distance!.Value))
            .OrderBy(r => r.DistanceKm)
            .ToList();
    }

    public Task RemoveAsync(string setKey, string memberId, CancellationToken cancellationToken)
        => Database.SortedSetRemoveAsync(setKey, memberId);
}
