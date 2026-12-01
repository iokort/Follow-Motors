using FollowMotors.Application.Abstractions;
using MediatR;
namespace FollowMotors.Application.Features.Clientes.Commands.RegistrarServicioTaller;
public sealed class RegistrarServicioTallerHandler(IGuardadoClientes guardado) : IRequestHandler<RegistrarServicioTallerCommand, Guid>
{
    public Task<Guid> Handle(RegistrarServicioTallerCommand solicitud, CancellationToken ct)
    {
        var datos = solicitud.Datos with
        {
            Descripcion = solicitud.Datos.Descripcion.Trim()
        };

        return guardado.RegistrarServicioAsync(solicitud.ActorId, solicitud.ClienteId, solicitud.MotoId, datos, ct);
    }
}
