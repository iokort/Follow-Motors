using FollowMotors.Api.Registro;
using FollowMotors.Application.Features.Registro.Modelos;
using FollowMotors.Application.Features.Registro.Queries.BuscarClientes;
using FollowMotors.Application.Features.Registro.Queries.ObtenerCatalogo;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace FollowMotors.Api.Controllers;

[ApiController]
[Authorize(Policy = "RegistrarClienteMoto")]
[Route("api/registro")]
public sealed class RegistroClienteMotoController(ISender mediador,
    ServicioRegistroHttp registro) : ControllerBase
{
    [HttpGet("clientes")]
    public async Task<ActionResult<IReadOnlyList<ClienteEncontradoDto>>> Buscar(
        [FromQuery] string termino, CancellationToken ct) =>
        Ok(await mediador.Send(new BuscarClientesQuery(termino), ct));

    [HttpGet("catalogo")]
    public async Task<ActionResult<CatalogoRegistroDto>> Catalogo(CancellationToken ct) =>
        Ok(await mediador.Send(new ObtenerCatalogoQuery(), ct));

    [HttpPost("clientes/{clienteId:guid}/cuenta")]
    [Authorize(Policy = "CrearCuentaCliente")]
    public async Task<ActionResult<Guid>> ActivarCuenta(Guid clienteId,
        [FromBody] SolicitudActivarCuentaDto datos, CancellationToken ct) =>
        Ok(await registro.ActivarCuentaAsync(User, clienteId, datos, ct));

    [HttpPost]
    public async Task<ActionResult<RegistroConfirmadoDto>> Guardar(
        [FromBody] SolicitudRegistroDto datos, CancellationToken ct) =>
        Ok(await registro.GuardarAsync(User, datos, ct));
}
