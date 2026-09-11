using BuscaAi.Application.Drivers.Commands.SetDriverAvailability;
using BuscaAi.Application.Drivers.Commands.UpdateDriverLocation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BuscaAi.Api.Controllers;

[ApiController]
[Route("api/drivers")]
public class DriversController(ISender sender) : ControllerBase
{
    [HttpPut("{id:guid}/location")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateLocation(Guid id, UpdateDriverLocationRequest request, CancellationToken cancellationToken)
    {
        await sender.Send(new UpdateDriverLocationCommand(id, request.Latitude, request.Longitude), cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:guid}/availability")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> SetAvailability(Guid id, SetDriverAvailabilityRequest request, CancellationToken cancellationToken)
    {
        await sender.Send(new SetDriverAvailabilityCommand(id, request.IsOnline), cancellationToken);
        return NoContent();
    }
}

public record UpdateDriverLocationRequest(double Latitude, double Longitude);

public record SetDriverAvailabilityRequest(bool IsOnline);
