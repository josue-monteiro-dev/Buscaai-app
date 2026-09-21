using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Entities;
using FluentValidation;
using MediatR;

namespace BuscaAi.Application.Customers;

public record CreateCustomerAddressCommand(Guid UserId, string Street, string Number, string City,
    string State, string ZipCode, double Latitude, double Longitude, string? Complement = null) : IRequest<Guid>;

public sealed class CreateCustomerAddressHandler(ICustomerRepository repository, IUserRepository users)
    : IRequestHandler<CreateCustomerAddressCommand, Guid>
{
    public async Task<Guid> Handle(CreateCustomerAddressCommand request, CancellationToken cancellationToken)
    {
        if (!await users.ExistsByIdAsync(request.UserId, cancellationToken))
            throw new KeyNotFoundException("Usuario nao encontrado.");
        var address = new Address(request.Street.Trim(), request.Number.Trim(), request.City.Trim(),
            request.State.Trim().ToUpperInvariant(), request.ZipCode.Trim(), request.Latitude, request.Longitude,
            request.Complement?.Trim(), request.UserId);
        await repository.AddAddressAsync(address, cancellationToken);
        return address.Id;
    }
}
public sealed class CreateCustomerAddressValidator : AbstractValidator<CreateCustomerAddressCommand>
{
    public CreateCustomerAddressValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Street).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Number).NotEmpty().MaximumLength(20);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().Matches("^[A-Za-z]{2}$");
        RuleFor(x => x.ZipCode).NotEmpty().Matches("^[0-9]{5}-?[0-9]{3}$");
        RuleFor(x => x.Complement).MaximumLength(200);
        RuleFor(x => x.Latitude).Must(double.IsFinite).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).Must(double.IsFinite).InclusiveBetween(-180, 180);
    }
}
