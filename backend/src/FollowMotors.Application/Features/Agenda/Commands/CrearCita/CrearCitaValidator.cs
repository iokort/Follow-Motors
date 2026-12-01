using FollowMotors.Application.Common;
using System.Text.RegularExpressions;
using FollowMotors.Domain.Agenda;
using FollowMotors.Application.Common.Validacion;
namespace FollowMotors.Application.Features.Agenda.Commands.CrearCita;
public sealed class CrearCitaValidator : IValidador<CrearCitaCommand>
{
    public void Validar(CrearCitaCommand s)
    {
        if(s.ActorId==Guid.Empty || s.Datos is null) throw new ExcepcionValidacion("Cita invalida.");
        var d=s.Datos;
        ValidarHorario(d.InicioLocal,d.DuracionMinutos,d.Motivo);
        if(!ReglasCita.TipoValido(d.TipoServicio)) throw new ExcepcionValidacion("Selecciona un tipo de servicio valido.");
        if(d.MotocicletaId.HasValue)
        {
            if(d.MotocicletaId==Guid.Empty || d.MarcaExterna is not null || d.ModeloExterno is not null || d.ContactoExterno is not null || d.TelefonoExterno is not null) throw new ExcepcionValidacion("Selecciona una moto registrada sin datos externos.");
        }
        else if(string.IsNullOrWhiteSpace(d.MarcaExterna) || d.MarcaExterna.Length>100 || d.MarcaExterna.Trim().Equals("CFMOTO",StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(d.ModeloExterno) || d.ModeloExterno.Length>150 || string.IsNullOrWhiteSpace(d.ContactoExterno) || d.ContactoExterno.Length>150 || string.IsNullOrWhiteSpace(d.TelefonoExterno) || !Regex.IsMatch(d.TelefonoExterno.Trim(),@"^[+0-9 ()-]{8,25}$")) throw new ExcepcionValidacion("Completa los datos de la unidad externa. Las CFMOTO deben registrarse primero.");
    }
    internal static void ValidarHorario(DateTime inicio,int duracion,string? motivo)
    {
        var ahora=FechaAgencia.HoraLocal(DateTimeOffset.UtcNow);
        if(inicio.Kind!=DateTimeKind.Unspecified || inicio<=ahora || inicio.Year>2100 || duracion<15 || duracion>480 || inicio.Second!=0 || inicio.Millisecond!=0) throw new ExcepcionValidacion("Selecciona una fecha y hora futura local, duracion de 15 a 480 minutos.");
        if(string.IsNullOrWhiteSpace(motivo) || motivo.Trim().Length>400) throw new ExcepcionValidacion("Indica el motivo (maximo 400 caracteres).");
    }
}
