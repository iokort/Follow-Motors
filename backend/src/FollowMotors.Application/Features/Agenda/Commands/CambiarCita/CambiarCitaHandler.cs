using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Domain.Agenda;
using MediatR;
namespace FollowMotors.Application.Features.Agenda.Commands.CambiarCita;
public sealed class CambiarCitaHandler(IGuardadoAgenda guardado) : IRequestHandler<CambiarCitaCommand, Guid>
{
    public Task<Guid> Handle(CambiarCitaCommand solicitud, CancellationToken ct)
    {
        string nuevo;
        switch (solicitud.Datos.Accion)
        {
            case "CONFIRMAR":
                nuevo = "CONFIRMADA";
                break;
            case "CANCELAR":
                nuevo = "CANCELADA";
                break;
            case "REPROGRAMAR":
                nuevo = "PROGRAMADA";
                break;
            default:
                throw new ExcepcionValidacion("Accion desconocida.");
        }
        if (!ReglasCita.PermiteCambio(solicitud.Datos.EstadoEsperado, nuevo))
        {
            throw new ExcepcionValidacion("La cita no admite ese cambio.");
        }

        var datos = solicitud.Datos with { Motivo = solicitud.Datos.Motivo?.Trim() };
        return guardado.CambiarAsync(solicitud.ActorId, solicitud.CitaId, datos, nuevo, ct);
    }
}
