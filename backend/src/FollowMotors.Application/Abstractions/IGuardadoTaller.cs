using FollowMotors.Application.Features.Taller.Modelos;
namespace FollowMotors.Application.Abstractions;
public interface IGuardadoTaller
{
    Task<Guid> CompletarAsync(Guid actor, Guid cita, CompletarTrabajoDto datos, CancellationToken ct);
    Task<Guid> EntregarAsync(Guid actor, Guid trabajo, CancellationToken ct);
    Task<Guid> ValidarAsync(Guid actor, Guid trabajo, ValidarTrabajoDto datos, CancellationToken ct);
}
