using FollowMotors.Application.Common;
using System.Text.RegularExpressions;
using System.Diagnostics.CodeAnalysis;
using FollowMotors.Application.Common.Validacion;
namespace FollowMotors.Application.Features.Clientes.Commands.EditarMoto;
public sealed class EditarMotoValidator : IValidador<EditarMotoCommand>
{
    public void Validar(EditarMotoCommand s)
    {
        if (s.ActorId == Guid.Empty || s.ClienteId == Guid.Empty || s.MotoId == Guid.Empty || s.Datos is null) Error("Motocicleta invalida.");
        if (string.IsNullOrWhiteSpace(s.Datos!.Vin) || !Regex.IsMatch(s.Datos.Vin.Trim().ToUpperInvariant(), @"^[A-Z0-9-]{8,32}$")) Error("VIN invalido (8 a 32 caracteres).");
        if (s.Datos.ModeloId == 0 || s.Datos.VarianteId == 0) Error("Modelo o variante invalidos.");
        var hoy = FechaAgencia.Hoy();
        if (s.Datos.FechaCompra.Year < 1950 || s.Datos.FechaCompra > hoy) Error("Fecha de compra invalida.");
    }
    [DoesNotReturn] private static void Error(string mensaje) => throw new ExcepcionValidacion(mensaje);
}
