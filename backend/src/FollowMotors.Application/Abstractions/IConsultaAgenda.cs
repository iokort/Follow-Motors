using FollowMotors.Application.Features.Agenda.Modelos;
namespace FollowMotors.Application.Abstractions;
public interface IConsultaAgenda
{
    Task<IReadOnlyList<CitaDto>> ListarAsync(DateOnly desde, DateOnly hasta, CancellationToken ct);
    Task<IReadOnlyList<CitaDto>> PendientesAsync(CancellationToken ct);
    Task<IReadOnlyList<UnidadAgendaDto>> UnidadesAsync(CancellationToken ct);
}
