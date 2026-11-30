using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FollowMotors.Application.Features.Reportes.Modelos;
using FollowMotors.Application.Features.Reportes.Queries.ObtenerReporte;
namespace FollowMotors.Api.Controllers;
[ApiController,Authorize,Route("api/reportes"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class ReportesController(ISender mediador):ControllerBase
{
    [HttpGet("mios"),Authorize(Policy="TallerMecanico")]
    public async Task<ActionResult<ReporteDto>> Mios(DateOnly desde,DateOnly hasta,CancellationToken ct)=>Ok(await mediador.Send(new ObtenerReporteQuery(desde,hasta,Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)),ct));
    [HttpGet("general"),Authorize(Policy="ReportesSupervision")]
    public async Task<ActionResult<ReporteDto>> General(DateOnly desde,DateOnly hasta,CancellationToken ct)=>Ok(await mediador.Send(new ObtenerReporteQuery(desde,hasta,null),ct));
}
