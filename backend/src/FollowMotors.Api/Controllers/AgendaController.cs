using System.Security.Claims;
using FollowMotors.Application.Features.Agenda.Modelos;
using FollowMotors.Application.Features.Agenda.Queries.ListarCitas;
using FollowMotors.Application.Features.Agenda.Queries.ListarUnidades;
using FollowMotors.Application.Features.Agenda.Commands.CrearCita;
using FollowMotors.Application.Features.Agenda.Commands.CambiarCita;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace FollowMotors.Api.Controllers;
[ApiController, Authorize(Policy="ConsultarAgendaGerente"), Route("api/agenda")]
public sealed class AgendaController(ISender mediador) : ControllerBase
{
    private Guid Actor => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    [HttpGet, ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public async Task<ActionResult<IReadOnlyList<CitaDto>>> Listar([FromQuery] DateOnly desde,[FromQuery] DateOnly hasta,CancellationToken ct) => Ok(await mediador.Send(new ListarCitasQuery(desde,hasta),ct));
    [HttpGet("unidades"), Authorize(Policy="CrearCitaGerente"), ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public async Task<ActionResult<IReadOnlyList<UnidadAgendaDto>>> Unidades(CancellationToken ct) => Ok(await mediador.Send(new ListarUnidadesQuery(),ct));
    [HttpPost, Authorize(Policy="CrearCitaGerente")]
    public async Task<ActionResult<Guid>> Crear(NuevaCitaDto datos,CancellationToken ct) => Ok(await mediador.Send(new CrearCitaCommand(Actor,datos),ct));
    [HttpPut("{id:guid}"), Authorize(Policy="ModificarCitaGerente")]
    public async Task<ActionResult<Guid>> Cambiar(Guid id,CambiarCitaDto datos,CancellationToken ct) => Ok(await mediador.Send(new CambiarCitaCommand(Actor,id,datos),ct));
}
