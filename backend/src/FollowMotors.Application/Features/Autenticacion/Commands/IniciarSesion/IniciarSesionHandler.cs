using FollowMotors.Application.Abstractions;
using MediatR;

namespace FollowMotors.Application.Features.Autenticacion.Commands.IniciarSesion;

public sealed class IniciarSesionHandler(
    IUsuarioRepository usuarios,
    IContrasenaHasher hasher)
    : IRequestHandler<IniciarSesionCommand, ResultadoLogin>
{
    public async Task<ResultadoLogin> Handle(
        IniciarSesionCommand solicitud, CancellationToken cancellationToken)
    {
        var correoNormalizado = solicitud.Correo.Trim().ToLowerInvariant();
        var usuario = await usuarios.ObtenerPorCorreoAsync(correoNormalizado, cancellationToken);

        // El servidor decide si puede iniciar sesion; Angular no valida los roles.
        if (usuario is null || !usuario.Activo || usuario.Roles.Count == 0 ||
            !hasher.Verificar(solicitud.Contrasena, usuario.HashContrasena))
            throw new CredencialesInvalidasException();

        return new ResultadoLogin(usuario.Id, usuario.Nombre, usuario.Correo,
            usuario.Roles, usuario.Permisos);
    }
}
