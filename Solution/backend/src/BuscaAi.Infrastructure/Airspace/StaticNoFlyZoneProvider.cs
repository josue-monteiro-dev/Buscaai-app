using BuscaAi.Application.Common.Interfaces;

namespace BuscaAi.Infrastructure.Airspace;

// Implementação MVP: verifica os waypoints contra uma lista estática de zonas de exclusão circulares.
// Ponto de extensão futuro para integração com dados de UTM/ANAC (seção 16 do PRODUCT_SPEC).
public class StaticNoFlyZoneProvider : INoFlyZoneProvider
{
    private static readonly IReadOnlyList<(double Latitude, double Longitude, double RadiusKm)> NoFlyZones =
    [
        // Exemplo: entorno de aeroportos/áreas restritas. Ajustar/alimentar por configuração ou integração externa.
    ];

    public Task<bool> IsRouteClearAsync(IReadOnlyList<GeoPoint> waypoints, CancellationToken cancellationToken)
    {
        foreach (var waypoint in waypoints)
        {
            foreach (var zone in NoFlyZones)
            {
                var distanceKm = Domain.Services.DistanceCalculator.CalculateKm(waypoint.Latitude, waypoint.Longitude, zone.Latitude, zone.Longitude);
                if (distanceKm <= zone.RadiusKm)
                {
                    return Task.FromResult(false);
                }
            }
        }

        return Task.FromResult(true);
    }
}
