using System.Security.Claims;
using FollowMotors.Application.Features.Cliente.Queries.ObtenerPanel;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace FollowMotors.Api.Controllers;

[ApiController]
[Authorize(Policy = "ConsultarPanelCliente")]
[Route("api/cliente")]
public sealed class ClienteController(ISender mediador) : ControllerBase
{
    [HttpGet("panel")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<PanelClienteDto>> Panel(CancellationToken ct) =>
        Ok(await mediador.Send(new ObtenerPanelQuery(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)), ct));
}
