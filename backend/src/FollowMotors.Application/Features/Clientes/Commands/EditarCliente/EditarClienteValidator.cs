using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Diagnostics.CodeAnalysis;
using FollowMotors.Application.Common.Validacion;
namespace FollowMotors.Application.Features.Clientes.Commands.EditarCliente;
public sealed class EditarClienteValidator : IValidador<EditarClienteCommand>
{
    public void Validar(EditarClienteCommand s)
    {
        if (s.ClienteId == Guid.Empty || s.ActorId == Guid.Empty || s.Datos is null) Error("Cliente invalido.");
        if (string.IsNullOrWhiteSpace(s.Datos!.Nombre) || s.Datos.Nombre.Trim().Length > 150) Error("Nombre obligatorio (maximo 150 caracteres).");
        if (s.Datos.Telefono is null || !Regex.IsMatch(s.Datos.Telefono.Trim(), @"^[+0-9 ()-]{8,25}$") || s.Datos.Telefono.Count(char.IsDigit) < 8) Error("Telefono invalido.");
        if (string.IsNullOrWhiteSpace(s.Datos.Correo) || s.Datos.Correo.Length > 254 || !MailAddress.TryCreate(s.Datos.Correo.Trim(), out var correo) || !string.Equals(correo.Address, s.Datos.Correo.Trim(), StringComparison.OrdinalIgnoreCase)) Error("Correo de contacto invalido.");
    }
    [DoesNotReturn] private static void Error(string mensaje) => throw new ExcepcionValidacion(mensaje);
}
