using FollowMotors.Application.Abstractions;
using MediatR;
namespace FollowMotors.Application.Features.Agenda.Commands.CrearCita;
public sealed class CrearCitaHandler(IGuardadoAgenda guardado) : IRequestHandler<CrearCitaCommand, Guid>
{
    public Task<Guid> Handle(CrearCitaCommand solicitud, CancellationToken ct)
    {
        var datos = solicitud.Datos with
        {
            Motivo = solicitud.Datos.Motivo.Trim(),
            MarcaExterna = solicitud.Datos.MarcaExterna?.Trim(),
            ModeloExterno = solicitud.Datos.ModeloExterno?.Trim(),
            ContactoExterno = solicitud.Datos.ContactoExterno?.Trim(),
            TelefonoExterno = solicitud.Datos.TelefonoExterno?.Trim()
        };

        return guardado.CrearAsync(solicitud.ActorId, datos, ct);
    }
}
