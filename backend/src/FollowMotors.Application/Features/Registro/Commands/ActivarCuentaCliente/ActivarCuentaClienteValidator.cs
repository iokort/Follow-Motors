using System.Net.Mail;
using FollowMotors.Application.Common.Validacion;
namespace FollowMotors.Application.Features.Registro.Commands.ActivarCuentaCliente;

public sealed class ActivarCuentaClienteValidator : IValidador<ActivarCuentaClienteCommand>
{
    public void Validar(ActivarCuentaClienteCommand solicitud)
    {
        if (solicitud.ActorId == Guid.Empty || solicitud.ClienteId == Guid.Empty)
            throw new ExcepcionValidacion("Selecciona un cliente valido.");
        if (string.IsNullOrWhiteSpace(solicitud.Correo) || solicitud.Correo.Length > 254 ||
            !MailAddress.TryCreate(solicitud.Correo.Trim(), out var correo) ||
            !string.Equals(correo.Address, solicitud.Correo.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new ExcepcionValidacion("Introduce un correo de acceso valido.");
        if (solicitud.Contrasena is null || solicitud.Contrasena.Length is < 12 or > 128)
            throw new ExcepcionValidacion("La contrasena requiere entre 12 y 128 caracteres.");
    }
}
