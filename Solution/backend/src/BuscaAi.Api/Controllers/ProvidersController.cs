using BuscaAi.Api.Authorization;
using BuscaAi.Application.Providers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BuscaAi.Api.Controllers;

[ApiController]
[Route("api/providers")]
public sealed class ProvidersController(ISender sender, ResourceAccess access) : ControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType(typeof(ProviderDashboardDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetProviderDashboardQuery(access.UserId), cancellationToken));
}
