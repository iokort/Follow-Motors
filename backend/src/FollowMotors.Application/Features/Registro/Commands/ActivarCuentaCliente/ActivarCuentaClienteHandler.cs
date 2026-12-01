using FollowMotors.Application.Abstractions;
using MediatR;
namespace FollowMotors.Application.Features.Registro.Commands.ActivarCuentaCliente;

public sealed class ActivarCuentaClienteHandler(IGuardadoCuentaCliente guardado, IContrasenaHasher hasher)
    : IRequestHandler<ActivarCuentaClienteCommand, Guid>
{
    public Task<Guid> Handle(ActivarCuentaClienteCommand solicitud, CancellationToken ct)
    {
        return guardado.ActivarAsync(solicitud.ActorId, solicitud.ClienteId, solicitud.Correo.Trim().ToLowerInvariant(),
            hasher.GenerarHash(solicitud.Contrasena), ct);
    }
}
