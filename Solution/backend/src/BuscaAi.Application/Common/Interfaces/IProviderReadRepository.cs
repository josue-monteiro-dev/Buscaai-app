using BuscaAi.Application.Providers;

namespace BuscaAi.Application.Common.Interfaces;

public interface IProviderReadRepository
{
    Task<ProviderDashboardDto> GetDashboardAsync(Guid userId, CancellationToken cancellationToken);
}
