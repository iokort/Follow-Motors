using FollowMotors.Application.Common;
using System.Net.Mail;
using System.Text.RegularExpressions;
using FollowMotors.Application.Common.Validacion;

namespace FollowMotors.Application.Features.Registro.Commands.RegistrarClienteMoto;

public sealed class RegistrarClienteMotoValidator : IValidador<RegistrarClienteMotoCommand>
{
    public void Validar(RegistrarClienteMotoCommand solicitud)
    {
        if (solicitud is null || solicitud.ActorId == Guid.Empty ||
            (solicitud.ClienteExistenteId.HasValue == (solicitud.ClienteNuevo is not null)))
            throw new ExcepcionValidacion("Selecciona un cliente existente o captura uno nuevo.");

        if (solicitud.ClienteExistenteId == Guid.Empty)
            throw new ExcepcionValidacion("Selecciona un cliente valido.");

        if (solicitud.ClienteNuevo is { } cliente)
        {
            // JSON puede contener null aun cuando los records declaren string no anulable.
            if (string.IsNullOrWhiteSpace(cliente.Nombre) || string.IsNullOrWhiteSpace(cliente.Apellidos) ||
                $"{cliente.Nombre.Trim()} {cliente.Apellidos.Trim()}".Length > 150)
                throw new ExcepcionValidacion("Revisa el nombre y los apellidos del cliente.");

            if (string.IsNullOrWhiteSpace(cliente.Correo) || cliente.Correo.Length > 254 ||
                !MailAddress.TryCreate(cliente.Correo.Trim(), out var correo) ||
                !string.Equals(correo.Address, cliente.Correo.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new ExcepcionValidacion("El cliente nuevo necesita un correo valido.");

            if (string.IsNullOrWhiteSpace(cliente.Telefono) || cliente.Telefono.Length > 25 ||
                !Regex.IsMatch(cliente.Telefono.Trim(), @"^[+0-9 ()-]{8,25}$"))
                throw new ExcepcionValidacion("Revisa el telefono del cliente.");
        }

        if (solicitud.ContrasenaNueva is not null)
        {
            if (solicitud.ClienteNuevo is null || !solicitud.PuedeCrearCuenta)
                throw new ExcepcionValidacion("No tienes permiso para crear esta cuenta.");
            if (solicitud.ContrasenaNueva.Length is < 12 or > 128)
                throw new ExcepcionValidacion("La contrasena requiere entre 12 y 128 caracteres.");
        }

        if (solicitud.Moto is not { } moto)
            throw new ExcepcionValidacion("Captura los datos de la motocicleta.");

        if (string.IsNullOrWhiteSpace(moto.Vin) ||
            !Regex.IsMatch(moto.Vin.Trim().ToUpperInvariant(), @"^[A-Z0-9-]{8,32}$"))
            throw new ExcepcionValidacion("El VIN/NIV debe tener de 8 a 32 caracteres validos.");
        if (moto.ModeloId == 0 || moto.PlanId == 0 || moto.VarianteId == 0)
            throw new ExcepcionValidacion("Selecciona modelo, variante y plan validos.");

        var hoyLocal = FechaAgencia.Hoy();
        if (moto.FechaCompra > hoyLocal || moto.FechaCompra.Year < 1950)
            throw new ExcepcionValidacion("La fecha de compra debe estar entre 1950 y hoy.");

        if (moto.Origen is not ("PRINCIPAL" or "OTRA_AGENCIA"))
            throw new ExcepcionValidacion("Selecciona la procedencia CFMOTO.");
        if (moto.Origen == "OTRA_AGENCIA" &&
            (string.IsNullOrWhiteSpace(moto.AgenciaOrigen) || moto.AgenciaOrigen.Length > 150))
            throw new ExcepcionValidacion("Indica la agencia CFMOTO de origen.");
    }
}
