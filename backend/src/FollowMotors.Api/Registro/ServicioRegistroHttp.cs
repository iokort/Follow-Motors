using System.Security.Claims;
using FollowMotors.Application.Features.Registro.Commands.ActivarCuentaCliente;
using FollowMotors.Application.Features.Registro.Commands.RegistrarClienteMoto;
using FollowMotors.Application.Features.Registro.Modelos;
using MediatR;
namespace FollowMotors.Api.Registro;

// Adaptador HTTP: extrae identidad autenticada y delega el caso de uso.
public sealed class ServicioRegistroHttp(ISender mediador)
{
    public Task<Guid> ActivarCuentaAsync(ClaimsPrincipal usuario, Guid clienteId,
        SolicitudActivarCuentaDto datos, CancellationToken ct) => mediador.Send(new ActivarCuentaClienteCommand(
            Guid.Parse(usuario.FindFirstValue(ClaimTypes.NameIdentifier)!), clienteId, datos.Correo, datos.Contrasena), ct);

    public Task<RegistroConfirmadoDto> GuardarAsync(ClaimsPrincipal usuario,
        SolicitudRegistroDto datos, CancellationToken ct)
    {
        var id = Guid.Parse(usuario.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var crearCuenta = usuario.HasClaim("permiso", "usuarios.crear");
        return mediador.Send(new RegistrarClienteMotoCommand(id, crearCuenta,
            datos.ClienteExistenteId, datos.ClienteNuevo, datos.Moto, datos.ContrasenaNueva), ct);
    }
}
