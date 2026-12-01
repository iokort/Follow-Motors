using FollowMotors.Application.Abstractions;
using FollowMotors.Domain.Registro;
using MediatR;
namespace FollowMotors.Application.Features.Clientes.Commands.EditarCliente;
public sealed class EditarClienteHandler(IGuardadoClientes guardado) : IRequestHandler<EditarClienteCommand, Guid>
{
    public Task<Guid> Handle(EditarClienteCommand solicitud, CancellationToken ct)
    {
        var datos = solicitud.Datos with
        {
            Nombre = solicitud.Datos.Nombre.Trim(),
            Telefono = solicitud.Datos.Telefono.Trim(),
            Correo = solicitud.Datos.Correo.Trim().ToLowerInvariant()
        };

        return guardado.EditarClienteAsync(solicitud.ActorId, solicitud.ClienteId, datos, ct);
    }
}
