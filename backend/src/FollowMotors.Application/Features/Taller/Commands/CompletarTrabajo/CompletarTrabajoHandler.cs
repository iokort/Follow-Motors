using MediatR;
using FollowMotors.Application.Abstractions;
namespace FollowMotors.Application.Features.Taller.Commands.CompletarTrabajo;
public sealed class CompletarTrabajoHandler(IGuardadoTaller repositorio) : IRequestHandler<CompletarTrabajoCommand, Guid>
{
    public Task<Guid> Handle(CompletarTrabajoCommand solicitud, CancellationToken ct)
    {
        var datos = solicitud.Datos with
        {
            Descripcion = solicitud.Datos.Descripcion.Trim()
        };

        return repositorio.CompletarAsync(solicitud.ActorId, solicitud.CitaId, datos, ct);
    }
}
