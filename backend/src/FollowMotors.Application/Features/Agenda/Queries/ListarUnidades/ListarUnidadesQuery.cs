using FollowMotors.Application.Features.Agenda.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Agenda.Queries.ListarUnidades;
public sealed record ListarUnidadesQuery : IRequest<IReadOnlyList<UnidadAgendaDto>>;
