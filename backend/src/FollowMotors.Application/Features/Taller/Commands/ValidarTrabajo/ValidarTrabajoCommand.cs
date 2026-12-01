using MediatR;
using FollowMotors.Application.Features.Taller.Modelos;
namespace FollowMotors.Application.Features.Taller.Commands.ValidarTrabajo;
public sealed record ValidarTrabajoCommand(Guid ActorId, Guid TrabajoId, ValidarTrabajoDto Datos) : IRequest<Guid>;
