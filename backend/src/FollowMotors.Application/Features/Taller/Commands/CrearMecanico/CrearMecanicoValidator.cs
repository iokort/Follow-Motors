using System.Net.Mail;
using FollowMotors.Application.Common.Validacion;
namespace FollowMotors.Application.Features.Taller.Commands.CrearMecanico;
public sealed class CrearMecanicoValidator : IValidador<CrearMecanicoCommand>
{
    public void Validar(CrearMecanicoCommand s)
    {
        var d=s.Datos;
        if(s.ActorId==Guid.Empty || d is null || string.IsNullOrWhiteSpace(d.Nombre) || d.Nombre.Length>150 || string.IsNullOrWhiteSpace(d.Correo) || d.Correo.Length>254 || !MailAddress.TryCreate(d.Correo.Trim(),out var correo) || correo.Address!=d.Correo.Trim() || d.Contrasena is null || d.Contrasena.Length<12 || d.Contrasena.Length>128)
            throw new ExcepcionValidacion("Indica nombre, correo valido y contrasena de 12 a 128 caracteres.");
    }
}
