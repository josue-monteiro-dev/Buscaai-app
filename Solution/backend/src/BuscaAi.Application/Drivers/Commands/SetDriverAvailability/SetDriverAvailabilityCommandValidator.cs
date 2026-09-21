using FluentValidation;

namespace BuscaAi.Application.Drivers.Commands.SetDriverAvailability;

public class SetDriverAvailabilityCommandValidator : AbstractValidator<SetDriverAvailabilityCommand>
{
    public SetDriverAvailabilityCommandValidator()
    {
        RuleFor(x => x.DriverId).NotEmpty();
    }
}
