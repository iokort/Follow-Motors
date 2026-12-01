using FollowMotors.Application.Features.Clientes.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Clientes.Commands.EditarMoto;
public sealed record EditarMotoCommand(Guid ActorId, Guid ClienteId, Guid MotoId, EditarMotoDto Datos) : IRequest<Guid>;
