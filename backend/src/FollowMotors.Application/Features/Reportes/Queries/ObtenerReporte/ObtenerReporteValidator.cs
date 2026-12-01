using FollowMotors.Application.Common.Validacion;
namespace FollowMotors.Application.Features.Reportes.Queries.ObtenerReporte;
public sealed class ObtenerReporteValidator:IValidador<ObtenerReporteQuery>
{
    public void Validar(ObtenerReporteQuery q)
    {
        if(q.Desde.Year<1950||q.Hasta.Year>2100||q.Hasta<q.Desde||q.Hasta.DayNumber-q.Desde.DayNumber>365||q.Mecanico==Guid.Empty)
            throw new ExcepcionValidacion("Selecciona un intervalo de hasta 366 dias.");
    }
}
