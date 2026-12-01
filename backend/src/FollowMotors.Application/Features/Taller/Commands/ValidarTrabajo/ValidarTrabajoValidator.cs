using FollowMotors.Application.Common.Validacion;
namespace FollowMotors.Application.Features.Taller.Commands.ValidarTrabajo;
public sealed class ValidarTrabajoValidator : IValidador<ValidarTrabajoCommand>
{
    public void Validar(ValidarTrabajoCommand s)
    {
        if(s.ActorId==Guid.Empty || s.TrabajoId==Guid.Empty || s.Datos is null || s.Datos.FechaEsperada.Year<1950 || s.Datos.KilometrajeEsperado>2000000 || string.IsNullOrWhiteSpace(s.Datos.DescripcionEsperada) || s.Datos.DescripcionEsperada.Length>1500 || s.Datos.Observaciones?.Length > 1000 || (!s.Datos.Aprobar && string.IsNullOrWhiteSpace(s.Datos.Observaciones)))
            throw new ExcepcionValidacion("Revisa los datos del trabajo, la fecha, kilometraje y observaciones.");
    }
}
