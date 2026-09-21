using BuscaAi.Domain.Constants;
using BuscaAi.Domain.Enums;
using FluentValidation;

namespace BuscaAi.Application.DeliveryRequests.Commands.CreateDeliveryRequest;

public class CreateDeliveryRequestCommandValidator : AbstractValidator<CreateDeliveryRequestCommand>
{
    public CreateDeliveryRequestCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.PickupAddressId).NotEmpty();
        RuleFor(x => x.DeliveryAddressId).NotEmpty();
        RuleFor(x => x.ItemDescription).NotEmpty().MaximumLength(500);
        RuleFor(x => x.ItemCategory).IsInEnum();
        RuleFor(x => x.DeliveryMode).IsInEnum();
        RuleFor(x => x.ItemWeightGrams).GreaterThan(0).When(x => x.ItemWeightGrams.HasValue);

        RuleFor(x => x.ItemWeightGrams)
            .NotNull()
            .WithMessage("Peso do item é obrigatório para solicitações via drone.")
            .When(x => x.DeliveryMode == DeliveryMode.Drone);

        RuleFor(x => x.ItemWeightGrams)
            .LessThanOrEqualTo(DeliveryRules.MaxDroneItemWeightGrams)
            .WithMessage($"Itens acima de {DeliveryRules.MaxDroneItemWeightGrams}g só podem ser entregues por entregador humano.")
            .When(x => x.DeliveryMode == DeliveryMode.Drone && x.ItemWeightGrams.HasValue);

        RuleFor(x => x.EstimatedItemValue)
            .GreaterThanOrEqualTo(0)
            .When(x => x.EstimatedItemValue.HasValue);

        RuleFor(x => x.PickupPin)
            .Matches("^[0-9]{4}$")
            .When(x => x.PickupPin is not null)
            .WithMessage("O PIN de retirada deve conter exatamente 4 dígitos.");

        RuleFor(x => x.DeliveryPin)
            .Matches("^[0-9]{4}$")
            .When(x => x.DeliveryPin is not null)
            .WithMessage("O PIN de entrega deve conter exatamente 4 dígitos.");
    }
}
