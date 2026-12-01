using MediatR;
using FollowMotors.Application.Features.Taller.Modelos;
namespace FollowMotors.Application.Features.Taller.Commands.CompletarTrabajo;
public sealed record CompletarTrabajoCommand(Guid ActorId, Guid CitaId, CompletarTrabajoDto Datos) : IRequest<Guid>;
