using MediatR;
namespace FollowMotors.Application.Features.Taller.Commands.EntregarTrabajo;
public sealed record EntregarTrabajoCommand(Guid ActorId, Guid TrabajoId):IRequest<Guid>;
