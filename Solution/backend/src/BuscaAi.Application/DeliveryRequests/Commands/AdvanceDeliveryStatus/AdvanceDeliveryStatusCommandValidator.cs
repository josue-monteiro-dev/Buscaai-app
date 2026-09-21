using BuscaAi.Domain.Enums;
using FluentValidation;

namespace BuscaAi.Application.DeliveryRequests.Commands.AdvanceDeliveryStatus;

public class AdvanceDeliveryStatusCommandValidator : AbstractValidator<AdvanceDeliveryStatusCommand>
{
    public AdvanceDeliveryStatusCommandValidator()
    {
        RuleFor(x => x.DeliveryRequestId).NotEmpty();
        RuleFor(x => x.Status)
            .Must(status => status is
                DeliveryRequestStatus.GoingToPickup or
                DeliveryRequestStatus.ArrivedAtPickup or
                DeliveryRequestStatus.ItemPickedUp or
                DeliveryRequestStatus.InTransit or
                DeliveryRequestStatus.ArrivedAtDestination or
                DeliveryRequestStatus.Delivered)
            .WithMessage("O status informado não é um avanço operacional válido.");

        RuleFor(x => x.Pin)
            .NotEmpty()
            .Length(4)
            .When(x => x.Status is DeliveryRequestStatus.ItemPickedUp or DeliveryRequestStatus.Delivered);
    }
}