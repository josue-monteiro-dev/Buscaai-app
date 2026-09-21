using BuscaAi.Application.Drivers.Commands.RegisterDriver;
using BuscaAi.Application.Drivers.Commands.SetDriverAvailability;
using BuscaAi.Application.Drivers.Commands.UpdateDriverLocation;
using MediatR;
using BuscaAi.Api.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuscaAi.Api.Controllers;

[ApiController]
[Route("api/drivers")]
public class DriversController(ISender sender, ResourceAccess access) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterDriverRequest request, CancellationToken cancellationToken)
    {
        access.RequireSelf(request.UserId);
        var driverId = await sender.Send(new RegisterDriverCommand(request.UserId, request.DocumentNumber, request.VehicleType), cancellationToken);
        return CreatedAtAction(nameof(Register), new { id = driverId }, new { id = driverId });
    }

    [HttpPut("{id:guid}/location")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateLocation(Guid id, UpdateDriverLocationRequest request, CancellationToken cancellationToken)
    {
        await access.RequireDriverAsync(id, cancellationToken);
        await sender.Send(new UpdateDriverLocationCommand(id, request.Latitude, request.Longitude), cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:guid}/availability")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> SetAvailability(Guid id, SetDriverAvailabilityRequest request, CancellationToken cancellationToken)
    {
        await access.RequireDriverAsync(id, cancellationToken);
        await sender.Send(new SetDriverAvailabilityCommand(id, request.IsOnline), cancellationToken);
        return NoContent();
    }
}

public record UpdateDriverLocationRequest(double Latitude, double Longitude);

public record SetDriverAvailabilityRequest(bool IsOnline);

public record RegisterDriverRequest(Guid UserId, string DocumentNumber, string VehicleType);
