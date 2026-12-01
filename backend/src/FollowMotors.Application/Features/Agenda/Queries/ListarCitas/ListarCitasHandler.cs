using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Agenda.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Agenda.Queries.ListarCitas;
public sealed class ListarCitasHandler(IConsultaAgenda consultas) : IRequestHandler<ListarCitasQuery, IReadOnlyList<CitaDto>>
{
    public Task<IReadOnlyList<CitaDto>> Handle(ListarCitasQuery solicitud, CancellationToken ct)
    {
        return consultas.ListarAsync(solicitud.Desde, solicitud.Hasta, ct);
    }
}
