using System.Net.Mail;
using FollowMotors.Application.Common.Validacion;

namespace FollowMotors.Application.Features.Autenticacion.Commands.IniciarSesion;

public sealed class IniciarSesionValidator : IValidador<IniciarSesionCommand>
{
    public void Validar(IniciarSesionCommand solicitud)
    {
        if (string.IsNullOrWhiteSpace(solicitud.Correo) ||
            solicitud.Correo.Length > 254 ||
            !MailAddress.TryCreate(solicitud.Correo, out var correo) ||
            !string.Equals(correo.Address, solicitud.Correo, StringComparison.OrdinalIgnoreCase))
            throw new ExcepcionValidacion("Introduce un correo electrónico válido.");

        if (string.IsNullOrWhiteSpace(solicitud.Contrasena) || solicitud.Contrasena.Length > 256)
            throw new ExcepcionValidacion("Introduce una contraseña válida.");
    }
}
