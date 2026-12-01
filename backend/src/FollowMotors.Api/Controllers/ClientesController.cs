using System.Security.Claims;
using FollowMotors.Application.Features.Clientes.Modelos;
using FollowMotors.Application.Features.Clientes.Queries.ObtenerDirectorio;
using FollowMotors.Application.Features.Clientes.Commands.EditarCliente;
using FollowMotors.Application.Features.Clientes.Commands.EditarMoto;
using FollowMotors.Application.Features.Clientes.Commands.RegistrarServicioTaller;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace FollowMotors.Api.Controllers;
[ApiController, Authorize(Policy="DirectorioGerente"), Route("api/clientes")]
public sealed class ClientesController(ISender mediador) : ControllerBase
{
    private Guid Actor => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    [HttpGet, ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public async Task<ActionResult<IReadOnlyList<FichaClienteDto>>> Directorio(CancellationToken ct) => Ok(await mediador.Send(new ObtenerDirectorioQuery(),ct));
    [HttpGet("tecnicos"), Authorize(Policy="RegistrarTaller")]
    public async Task<ActionResult<IReadOnlyList<TecnicoDto>>> Tecnicos(CancellationToken ct) => Ok(await mediador.Send(new ObtenerTecnicosQuery(),ct));
    [HttpPut("{clienteId:guid}"), Authorize(Policy="EditarClientes")]
    public async Task<ActionResult<Guid>> Editar(Guid clienteId,EditarClienteDto datos,CancellationToken ct) => Ok(await mediador.Send(new EditarClienteCommand(Actor,clienteId,datos),ct));
    [HttpPut("{clienteId:guid}/motos/{motoId:guid}"), Authorize(Policy="EditarMotos")]
    public async Task<ActionResult<Guid>> EditarMoto(Guid clienteId,Guid motoId,EditarMotoDto datos,CancellationToken ct) => Ok(await mediador.Send(new EditarMotoCommand(Actor,clienteId,motoId,datos),ct));
    [HttpPost("{clienteId:guid}/motos/{motoId:guid}/servicios"), Authorize(Policy="RegistrarTaller")]
    public async Task<ActionResult<Guid>> RegistrarServicio(Guid clienteId,Guid motoId,ServicioTallerDto datos,CancellationToken ct) => Ok(await mediador.Send(new RegistrarServicioTallerCommand(Actor,clienteId,motoId,datos),ct));
}
