using FollowMotors.Application.Features.Agenda.Modelos;
namespace FollowMotors.Application.Abstractions;
public interface IGuardadoAgenda
{
    Task<Guid> CrearAsync(Guid actor, NuevaCitaDto datos, CancellationToken ct);
    Task<Guid> CambiarAsync(Guid actor, Guid id, CambiarCitaDto datos, string estadoNuevo, CancellationToken ct);
}
