using System.Net.Mail;
using FollowMotors.Application.Common.Validacion;

namespace FollowMotors.Application.Features.Autenticacion.Commands.IniciarSesion;

public sealed class IniciarSesionValidator : IValidador<IniciarSesionCommand>
{
    public void Validar(IniciarSesionCommand solicitud)
    {
        var correoNormalizado = solicitud.Correo?.Trim();
        if (string.IsNullOrWhiteSpace(correoNormalizado) ||
            correoNormalizado.Length > 254 ||
            !MailAddress.TryCreate(correoNormalizado, out var correo) ||
            !string.Equals(correo.Address, correoNormalizado, StringComparison.OrdinalIgnoreCase))
            throw new ExcepcionValidacion("Introduce un correo electrónico válido.");

        if (string.IsNullOrWhiteSpace(solicitud.Contrasena) || solicitud.Contrasena.Length > 256)
            throw new ExcepcionValidacion("Introduce una contraseña válida.");
    }
}
