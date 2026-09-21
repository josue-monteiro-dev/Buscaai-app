using BuscaAi.Application.Common.Interfaces;
using FluentValidation;
using MediatR;

namespace BuscaAi.Application.Customers;

public record CustomerAddressDto(Guid Id, string Street, string Number, string? Complement, string City,
    string State, string ZipCode, double Latitude, double Longitude);
public record CustomerDeliveryDto(Guid Id, string ItemDescription, string DeliveryMode, string Status,
    decimal SuggestedPrice, decimal MinSuggestedPrice, decimal MaxSuggestedPrice,
    Guid? SelectedOfferId, decimal? AcceptedPrice, DateTimeOffset CreatedAt,
    CustomerAddressDto? PickupAddress, CustomerAddressDto? DeliveryAddress, string? PickupInstructions);
public record CustomerDeliveryPage(IReadOnlyList<CustomerDeliveryDto> Items, int Page, bool HasMore);
public record ListCustomerAddressesQuery(Guid UserId) : IRequest<IReadOnlyList<CustomerAddressDto>>;
public record ListCustomerDeliveriesQuery(Guid UserId, int Page = 1) : IRequest<CustomerDeliveryPage>;
public record GetCustomerDeliveryQuery(Guid UserId, Guid Id) : IRequest<CustomerDeliveryDto>;

public sealed class ListCustomerAddressesHandler(ICustomerRepository repository)
    : IRequestHandler<ListCustomerAddressesQuery, IReadOnlyList<CustomerAddressDto>>
{
    public Task<IReadOnlyList<CustomerAddressDto>> Handle(ListCustomerAddressesQuery request, CancellationToken cancellationToken)
        => repository.ListAddressesAsync(request.UserId, cancellationToken);
}
public sealed class ListCustomerDeliveriesHandler(ICustomerRepository repository)
    : IRequestHandler<ListCustomerDeliveriesQuery, CustomerDeliveryPage>
{
    public Task<CustomerDeliveryPage> Handle(ListCustomerDeliveriesQuery request, CancellationToken cancellationToken)
        => repository.ListDeliveriesAsync(request.UserId, request.Page, cancellationToken);
}
public sealed class GetCustomerDeliveryHandler(ICustomerRepository repository)
    : IRequestHandler<GetCustomerDeliveryQuery, CustomerDeliveryDto>
{
    public async Task<CustomerDeliveryDto> Handle(GetCustomerDeliveryQuery request, CancellationToken cancellationToken)
        => await repository.GetDeliveryAsync(request.UserId, request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Solicitacao nao encontrada.");
}
public sealed class ListCustomerDeliveriesValidator : AbstractValidator<ListCustomerDeliveriesQuery>
{
    public ListCustomerDeliveriesValidator() => RuleFor(x => x.Page).InclusiveBetween(1, 10000);
}
