using FluentValidation;

namespace BuscaAi.Application.Drones.Commands.RegisterDrone;

public class RegisterDroneCommandValidator : AbstractValidator<RegisterDroneCommand>
{
    public RegisterDroneCommandValidator()
    {
        RuleFor(x => x.FleetOperatorId).NotEmpty();
        RuleFor(x => x.Model).NotEmpty().MaximumLength(100);
        RuleFor(x => x.MaxPayloadGrams).GreaterThan(0);
        RuleFor(x => x.MaxRangeMeters).GreaterThan(0);
    }
}
