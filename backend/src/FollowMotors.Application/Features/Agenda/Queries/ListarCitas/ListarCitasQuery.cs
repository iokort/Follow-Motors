using FollowMotors.Application.Features.Agenda.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Agenda.Queries.ListarCitas;
public sealed record ListarCitasQuery(DateOnly Desde, DateOnly Hasta) : IRequest<IReadOnlyList<CitaDto>>;
