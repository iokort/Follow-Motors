using FollowMotors.Application.Common;
using System.Diagnostics.CodeAnalysis;
using FollowMotors.Application.Common.Validacion;
namespace FollowMotors.Application.Features.Clientes.Commands.RegistrarServicioTaller;
public sealed class RegistrarServicioTallerValidator : IValidador<RegistrarServicioTallerCommand>
{
    public void Validar(RegistrarServicioTallerCommand s)
    {
        if (s.ActorId == Guid.Empty || s.ClienteId == Guid.Empty || s.MotoId == Guid.Empty || s.Datos is null || s.Datos.TecnicoId == Guid.Empty) Error("Selecciona cliente, moto y tecnico.");
        var hoy = FechaAgencia.Hoy();
        if (s.Datos!.Fecha.Year < 1950 || s.Datos.Fecha > hoy || s.Datos.Kilometraje > 2000000) Error("Fecha o kilometraje invalido.");
        if (string.IsNullOrWhiteSpace(s.Datos.Descripcion) || s.Datos.Descripcion.Trim().Length > 1500) Error("Describe el servicio (maximo 1500 caracteres).");
    }
    [DoesNotReturn] private static void Error(string mensaje) => throw new ExcepcionValidacion(mensaje);
}
