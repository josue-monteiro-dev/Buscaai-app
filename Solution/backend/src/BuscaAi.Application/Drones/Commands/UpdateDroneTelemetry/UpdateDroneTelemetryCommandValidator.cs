using FluentValidation;

namespace BuscaAi.Application.Drones.Commands.UpdateDroneTelemetry;

public class UpdateDroneTelemetryCommandValidator : AbstractValidator<UpdateDroneTelemetryCommand>
{
    public UpdateDroneTelemetryCommandValidator()
    {
        RuleFor(x => x.DroneId).NotEmpty();
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        RuleFor(x => x.BatteryPercentage).InclusiveBetween(0, 100);
    }
}
