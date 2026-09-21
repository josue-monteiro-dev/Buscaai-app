using BuscaAi.Application.FleetOperators.Commands.RegisterFleetOperator;
using MediatR;
using BuscaAi.Api.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuscaAi.Api.Controllers;

[ApiController]
[Route("api/fleet-operators")]
public class FleetOperatorsController(ISender sender, ResourceAccess access) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterFleetOperatorRequest request, CancellationToken cancellationToken)
    {
        var fleetOperatorId = await sender.Send(new RegisterFleetOperatorCommand(request.Name, request.LicenseNumber, access.UserId), cancellationToken);
        return CreatedAtAction(nameof(Register), new { id = fleetOperatorId }, new { id = fleetOperatorId });
    }
}

public record RegisterFleetOperatorRequest(string Name, string LicenseNumber);
