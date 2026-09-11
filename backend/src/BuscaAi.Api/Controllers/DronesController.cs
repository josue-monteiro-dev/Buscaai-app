using BuscaAi.Application.Drones.Commands.ChangeDroneStatus;
using BuscaAi.Application.Drones.Commands.UpdateDroneTelemetry;
using BuscaAi.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BuscaAi.Api.Controllers;

[ApiController]
[Route("api/drones")]
public class DronesController(ISender sender) : ControllerBase
{
    [HttpPut("{id:guid}/telemetry")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateTelemetry(Guid id, UpdateDroneTelemetryRequest request, CancellationToken cancellationToken)
    {
        await sender.Send(new UpdateDroneTelemetryCommand(id, request.Latitude, request.Longitude, request.BatteryPercentage), cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeDroneStatusRequest request, CancellationToken cancellationToken)
    {
        await sender.Send(new ChangeDroneStatusCommand(id, request.Status), cancellationToken);
        return NoContent();
    }
}

public record UpdateDroneTelemetryRequest(double Latitude, double Longitude, int BatteryPercentage);

public record ChangeDroneStatusRequest(DroneStatus Status);
