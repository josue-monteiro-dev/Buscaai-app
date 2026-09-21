using BuscaAi.Application.Operations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuscaAi.Api.Controllers;

[ApiController]
[Route("api/operations")]
[Authorize(Roles = "Admin,Ops,Support")]
public sealed class OperationsController(ISender sender) : ControllerBase
{
    [HttpGet("requests")]
    [ProducesResponseType(typeof(IReadOnlyList<OperationRequestDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListRequests(CancellationToken cancellationToken)
        => Ok(await sender.Send(new ListRecentOperationsQuery(), cancellationToken));
}
