using BuscaAi.Application.Drones.Commands.ChangeDroneStatus;
using BuscaAi.Application.Drones.Commands.RegisterDrone;
using BuscaAi.Application.Drones.Commands.UpdateDroneTelemetry;
using BuscaAi.Domain.Enums;
using MediatR;
using BuscaAi.Api.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuscaAi.Api.Controllers;

[ApiController]
[Route("api/drones")]
public class DronesController(ISender sender, ResourceAccess access) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterDroneRequest request, CancellationToken cancellationToken)
    {
        await access.RequireOperatorAsync(request.FleetOperatorId, cancellationToken);
        var droneId = await sender.Send(
            new RegisterDroneCommand(request.FleetOperatorId, request.Model, request.MaxPayloadGrams, request.MaxRangeMeters, request.CurrentStationId),
            cancellationToken);
        return CreatedAtAction(nameof(Register), new { id = droneId }, new { id = droneId });
    }

    [HttpPut("{id:guid}/telemetry")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateTelemetry(Guid id, UpdateDroneTelemetryRequest request, CancellationToken cancellationToken)
    {
        await access.RequireDroneAsync(id, cancellationToken);
        await sender.Send(new UpdateDroneTelemetryCommand(id, request.Latitude, request.Longitude, request.BatteryPercentage), cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeDroneStatusRequest request, CancellationToken cancellationToken)
    {
        await access.RequireDroneAsync(id, cancellationToken);
        await sender.Send(new ChangeDroneStatusCommand(id, request.Status), cancellationToken);
        return NoContent();
    }
}

public record UpdateDroneTelemetryRequest(double Latitude, double Longitude, int BatteryPercentage);

public record ChangeDroneStatusRequest(DroneStatus Status);

public record RegisterDroneRequest(Guid FleetOperatorId, string Model, int MaxPayloadGrams, int MaxRangeMeters, Guid? CurrentStationId);
