using System.Security.Claims;
using FollowMotors.Application.Features.Taller.Commands.EntregarTrabajo;
using FollowMotors.Application.Features.Taller.Queries.Evidencia;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FollowMotors.Application.Features.Agenda.Modelos;
using FollowMotors.Application.Features.Agenda.Queries.ListarCitas;
using FollowMotors.Application.Features.Taller.Commands.CompletarTrabajo;
using FollowMotors.Application.Features.Taller.Commands.ValidarTrabajo;
using FollowMotors.Application.Features.Taller.Commands.CrearMecanico;
using FollowMotors.Application.Features.Taller.Queries.Pendientes;
using FollowMotors.Application.Features.Taller.Modelos;
namespace FollowMotors.Api.Controllers;
[ApiController,Authorize,Route("api/taller")]
public sealed class TallerController(ISender mediador):ControllerBase
{
    private Guid Actor=>Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    [HttpGet("agenda"),Authorize(Policy="TallerMecanico"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public async Task<ActionResult<IReadOnlyList<CitaDto>>> Agenda(DateOnly desde,DateOnly hasta,CancellationToken ct)=>Ok(await mediador.Send(new ListarCitasQuery(desde,hasta),ct));
    [HttpGet("pendientes"),Authorize(Policy="ValidarTaller"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public async Task<ActionResult<IReadOnlyList<CitaDto>>> Pendientes(CancellationToken ct)=>Ok(await mediador.Send(new PendientesQuery(),ct));
    [HttpPost("citas/{id:guid}/completar"),Authorize(Policy="TallerMecanico")]
    public async Task<ActionResult<Guid>> Completar(Guid id,CompletarTrabajoDto datos,CancellationToken ct)=>Ok(await mediador.Send(new CompletarTrabajoCommand(Actor,id,datos),ct));
    [HttpPut("trabajos/{id:guid}/validar"),Authorize(Policy="ValidarTaller")]
    public async Task<ActionResult<Guid>> Validar(Guid id,ValidarTrabajoDto datos,CancellationToken ct)=>Ok(await mediador.Send(new ValidarTrabajoCommand(Actor,id,datos),ct));
    [HttpPost("trabajos/{id:guid}/entregar"),Authorize(Policy="TallerMecanico")]
    public async Task<ActionResult<Guid>> Entregar(Guid id,CancellationToken ct)=>Ok(await mediador.Send(new EntregarTrabajoCommand(Actor,id),ct));
    [HttpGet("trabajos/{id:guid}/mi-evidencia"),Authorize(Policy="TallerMecanico"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public async Task<ActionResult<EvidenciaDto>> MiEvidencia(Guid id,CancellationToken ct)=>Ok(await mediador.Send(new EvidenciaQuery(id,Actor),ct));
    [HttpGet("trabajos/{id:guid}/evidencia"),Authorize(Policy="ValidarTaller"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public async Task<ActionResult<EvidenciaDto>> Evidencia(Guid id,CancellationToken ct)=>Ok(await mediador.Send(new EvidenciaQuery(id,null),ct));
    [HttpPost("mecanicos"),Authorize(Policy="CrearMecanico")]
    public async Task<ActionResult<Guid>> CrearMecanico(CrearMecanicoDto datos,CancellationToken ct)=>Ok(await mediador.Send(new CrearMecanicoCommand(Actor,datos),ct));
}
