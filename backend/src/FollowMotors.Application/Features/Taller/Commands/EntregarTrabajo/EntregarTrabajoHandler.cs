using MediatR;
using FollowMotors.Application.Abstractions;
namespace FollowMotors.Application.Features.Taller.Commands.EntregarTrabajo;
public sealed class EntregarTrabajoHandler(IGuardadoTaller repositorio) : IRequestHandler<EntregarTrabajoCommand, Guid>
{
    public Task<Guid> Handle(EntregarTrabajoCommand solicitud, CancellationToken ct)
    {
        return repositorio.EntregarAsync(solicitud.ActorId, solicitud.TrabajoId, ct);
    }
}
