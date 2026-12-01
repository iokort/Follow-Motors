using System.Net.Mail;
using FollowMotors.Application.Common.Validacion;

namespace FollowMotors.Application.Features.Autenticacion.Commands.CrearGerenteInicial;

public sealed class CrearGerenteInicialValidator : IValidador<CrearGerenteInicialCommand>
{
    public void Validar(CrearGerenteInicialCommand solicitud)
    {
        if (solicitud.Rol is not ("GERENTE" or "DIRECTOR")) throw new ExcepcionValidacion("Rol de inicializacion invalido.");
        if (string.IsNullOrWhiteSpace(solicitud.Nombre) || solicitud.Nombre.Trim().Length > 150)
            throw new ExcepcionValidacion("El nombre debe tener entre 1 y 150 caracteres.");

        var correo = solicitud.Correo?.Trim() ?? string.Empty;
        if (correo.Length > 254 || !MailAddress.TryCreate(correo, out var direccion) ||
            !string.Equals(direccion.Address, correo, StringComparison.OrdinalIgnoreCase))
            throw new ExcepcionValidacion("Indica un correo electrónico válido.");

        if (string.IsNullOrWhiteSpace(solicitud.Contrasena) ||
            solicitud.Contrasena.Length < 12 || solicitud.Contrasena.Length > 256)
            throw new ExcepcionValidacion("La contraseña debe tener de 12 a 256 caracteres.");
    }
}
