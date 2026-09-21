namespace BuscaAi.Application.Common.Interfaces;

// Porta para checagem de condições climáticas antes da decolagem (seção 16 do PRODUCT_SPEC). Implementação real integraria com um provedor meteorológico.
public interface IWeatherProvider
{
    Task<bool> IsSafeForFlightAsync(double latitude, double longitude, CancellationToken cancellationToken);
}
