using FollowMotors.Application.Common.Validacion;
using FollowMotors.Domain.Agenda;
using FollowMotors.Application.Features.Agenda.Commands.CrearCita;
namespace FollowMotors.Application.Features.Agenda.Commands.CambiarCita;
public sealed class CambiarCitaValidator : IValidador<CambiarCitaCommand>
{
    public void Validar(CambiarCitaCommand s)
    {
        if(s.ActorId==Guid.Empty || s.CitaId==Guid.Empty || s.Datos is null || s.Datos.EstadoEsperado is not ("PROGRAMADA" or "CONFIRMADA") || s.Datos.InicioEsperado.Year<1950) throw new ExcepcionValidacion("Cita invalida o cerrada.");
        if(s.Datos.Accion=="REPROGRAMAR")
        {
            CrearCitaValidator.ValidarHorario(s.Datos.InicioLocal ?? default,s.Datos.DuracionMinutos ?? 0,s.Datos.Motivo);
            if(!ReglasCita.TipoValido(s.Datos.TipoServicio)) throw new ExcepcionValidacion("Selecciona un tipo de servicio valido.");
        }
        else if(s.Datos.Accion is not ("CONFIRMAR" or "CANCELAR") || s.Datos.InicioLocal.HasValue || s.Datos.DuracionMinutos.HasValue || s.Datos.Motivo is not null || s.Datos.TipoServicio is not null) throw new ExcepcionValidacion("Accion invalida.");
    }
}
