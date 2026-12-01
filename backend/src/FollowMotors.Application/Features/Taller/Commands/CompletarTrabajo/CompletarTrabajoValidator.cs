using FollowMotors.Application.Common;
using FollowMotors.Application.Common.Validacion;
namespace FollowMotors.Application.Features.Taller.Commands.CompletarTrabajo;
public sealed class CompletarTrabajoValidator : IValidador<CompletarTrabajoCommand>
{
    public void Validar(CompletarTrabajoCommand s)
    {
        if(s.ActorId==Guid.Empty || s.CitaId==Guid.Empty || s.Datos is null || s.Datos.Fecha.Year < 1950 || s.Datos.Fecha > FechaAgencia.Hoy() || s.Datos.Kilometraje > 2000000 || string.IsNullOrWhiteSpace(s.Datos.Descripcion) || s.Datos.Descripcion.Length > 1500 || !ValidadorEvidencia.EsValida(s.Datos.EvidenciaFoto))
            throw new ExcepcionValidacion("Revisa los datos del trabajo, la fecha, kilometraje, observaciones y foto (JPG/PNG de hasta 512 KB).");
    }
}
