using BuscaAi.Application.Common.Interfaces;
using MediatR;

namespace BuscaAi.Application.Operations;

public record OperationRequestDto(Guid Id, string ItemDescription, string PickupCity,
    string DeliveryCity, string DeliveryMode, string Status, DateTimeOffset CreatedAt);

public record ListRecentOperationsQuery : IRequest<IReadOnlyList<OperationRequestDto>>;

public sealed class ListRecentOperationsQueryHandler(IOperationsReadRepository repository)
    : IRequestHandler<ListRecentOperationsQuery, IReadOnlyList<OperationRequestDto>>
{
    public Task<IReadOnlyList<OperationRequestDto>> Handle(
        ListRecentOperationsQuery request, CancellationToken cancellationToken)
        => repository.ListRecentAsync(cancellationToken);
}
