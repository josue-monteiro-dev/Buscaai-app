namespace BuscaAi.Application.Common.Interfaces;

public record GeoPoint(double Latitude, double Longitude);

// Porta para validação de zonas de exclusão aérea (seção 16 do PRODUCT_SPEC). Implementação real integraria com dados de UTM/ANAC.
public interface INoFlyZoneProvider
{
    Task<bool> IsRouteClearAsync(IReadOnlyList<GeoPoint> waypoints, CancellationToken cancellationToken);
}
