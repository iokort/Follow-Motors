using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Agenda.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Agenda.Queries.ListarUnidades;
public sealed class ListarUnidadesHandler(IConsultaAgenda consultas) : IRequestHandler<ListarUnidadesQuery, IReadOnlyList<UnidadAgendaDto>>
{
    public Task<IReadOnlyList<UnidadAgendaDto>> Handle(ListarUnidadesQuery solicitud, CancellationToken ct)
    {
        return consultas.UnidadesAsync(ct);
    }
}
