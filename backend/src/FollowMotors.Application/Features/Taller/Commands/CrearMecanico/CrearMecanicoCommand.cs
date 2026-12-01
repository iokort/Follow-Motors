using MediatR;
using FollowMotors.Application.Features.Taller.Modelos;
namespace FollowMotors.Application.Features.Taller.Commands.CrearMecanico;
public sealed record CrearMecanicoCommand(Guid ActorId, CrearMecanicoDto Datos) : IRequest<Guid>;
