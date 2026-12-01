using MediatR;
using FollowMotors.Application.Abstractions;
namespace FollowMotors.Application.Features.Taller.Commands.CrearMecanico;
public sealed class CrearMecanicoHandler(IGuardadoMecanico repositorio, IContrasenaHasher hasher) : IRequestHandler<CrearMecanicoCommand, Guid>
{
    public Task<Guid> Handle(CrearMecanicoCommand solicitud, CancellationToken ct)
    {
        return repositorio.CrearMecanicoAsync(
            solicitud.ActorId,
            solicitud.Datos.Nombre.Trim(),
            solicitud.Datos.Correo.Trim().ToLowerInvariant(),
            hasher.GenerarHash(solicitud.Datos.Contrasena),
            ct);
    }
}
