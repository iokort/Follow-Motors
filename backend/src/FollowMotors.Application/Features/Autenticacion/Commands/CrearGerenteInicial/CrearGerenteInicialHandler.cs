using FollowMotors.Application.Abstractions;
using MediatR;

namespace FollowMotors.Application.Features.Autenticacion.Commands.CrearGerenteInicial;

public sealed class CrearGerenteInicialHandler(IUsuarioRepository usuarios, IContrasenaHasher hasher)
    : IRequestHandler<CrearGerenteInicialCommand>
{
    public async Task Handle(CrearGerenteInicialCommand solicitud, CancellationToken cancellationToken)
    {
        if(solicitud.Rol=="DIRECTOR") { await usuarios.CrearPrimerDirectorAsync(solicitud.Nombre.Trim(), solicitud.Correo.Trim().ToLowerInvariant(), hasher.GenerarHash(solicitud.Contrasena), cancellationToken); return; }
        await usuarios.CrearPrimerGerenteAsync(
            solicitud.Nombre.Trim(),
            solicitud.Correo.Trim().ToLowerInvariant(),
            hasher.GenerarHash(solicitud.Contrasena),
            cancellationToken);
    }
}
