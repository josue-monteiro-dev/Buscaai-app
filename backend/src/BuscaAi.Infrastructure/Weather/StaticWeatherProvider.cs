using BuscaAi.Application.Common.Interfaces;

namespace BuscaAi.Infrastructure.Weather;

// Implementação MVP: sempre considera o clima seguro para voo.
// Ponto de extensão futuro para integração com um provedor meteorológico real (seção 16 do PRODUCT_SPEC).
public class StaticWeatherProvider : IWeatherProvider
{
    public Task<bool> IsSafeForFlightAsync(double latitude, double longitude, CancellationToken cancellationToken)
        => Task.FromResult(true);
}
