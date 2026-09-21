using BuscaAi.Application.Stations.Commands.CreateStation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuscaAi.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Ops")]
[Route("api/stations")]
public class StationsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateStationRequest request, CancellationToken cancellationToken)
    {
        var stationId = await sender.Send(new CreateStationCommand(request.Name, request.Latitude, request.Longitude, request.Capacity), cancellationToken);
        return CreatedAtAction(nameof(Create), new { id = stationId }, new { id = stationId });
    }
}

public record CreateStationRequest(string Name, double Latitude, double Longitude, int Capacity);
