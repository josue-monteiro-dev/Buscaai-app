using FluentValidation;

namespace BuscaAi.Application.FleetOperators.Commands.RegisterFleetOperator;

public class RegisterFleetOperatorCommandValidator : AbstractValidator<RegisterFleetOperatorCommand>
{
    public RegisterFleetOperatorCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.LicenseNumber).NotEmpty().MaximumLength(50);
    }
}
