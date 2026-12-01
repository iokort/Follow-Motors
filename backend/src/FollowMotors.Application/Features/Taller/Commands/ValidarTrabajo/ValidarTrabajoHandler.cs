using MediatR;
using FollowMotors.Application.Abstractions;
namespace FollowMotors.Application.Features.Taller.Commands.ValidarTrabajo;
public sealed class ValidarTrabajoHandler(IGuardadoTaller repositorio) : IRequestHandler<ValidarTrabajoCommand, Guid>
{
    public Task<Guid> Handle(ValidarTrabajoCommand solicitud, CancellationToken ct)
    {
        return repositorio.ValidarAsync(solicitud.ActorId, solicitud.TrabajoId, solicitud.Datos, ct);
    }
}
