using FluentValidation;

namespace BuscaAi.Application.Drones.Commands.ChangeDroneStatus;

public class ChangeDroneStatusCommandValidator : AbstractValidator<ChangeDroneStatusCommand>
{
    public ChangeDroneStatusCommandValidator()
    {
        RuleFor(x => x.DroneId).NotEmpty();
        RuleFor(x => x.Status).IsInEnum();
    }
}
