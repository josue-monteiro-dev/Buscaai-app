using BuscaAi.Application.Operations;

namespace BuscaAi.Application.Common.Interfaces;

public interface IOperationsReadRepository
{
    Task<IReadOnlyList<OperationRequestDto>> ListRecentAsync(CancellationToken cancellationToken);
}
