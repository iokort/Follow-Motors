using MediatR;
using FollowMotors.Application.Features.Agenda.Modelos;
namespace FollowMotors.Application.Features.Taller.Queries.Pendientes;
public sealed record PendientesQuery : IRequest<IReadOnlyList<CitaDto>>;
