using MediatR;
using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Agenda.Modelos;
namespace FollowMotors.Application.Features.Taller.Queries.Pendientes;
public sealed class PendientesHandler(IConsultaAgenda consultas) : IRequestHandler<PendientesQuery, IReadOnlyList<CitaDto>>
{
    public Task<IReadOnlyList<CitaDto>> Handle(PendientesQuery solicitud, CancellationToken ct)
    {
        return consultas.PendientesAsync(ct);
    }
}
