using FollowMotors.Application.Common.Validacion;
namespace FollowMotors.Application.Features.Agenda.Queries.ListarCitas;
public sealed class ListarCitasValidator : IValidador<ListarCitasQuery>
{
    public void Validar(ListarCitasQuery s) { if(s.Desde.Year<1950 || s.Hasta.Year>2100 || s.Hasta<s.Desde || s.Hasta.DayNumber-s.Desde.DayNumber>92) throw new ExcepcionValidacion("Selecciona un intervalo de hasta 93 dias."); }
}
